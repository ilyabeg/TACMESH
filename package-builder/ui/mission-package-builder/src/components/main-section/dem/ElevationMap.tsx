import { useEffect, useRef } from "react";
import { getDtedBytes, pullOriginAndDimensions, getElevationsData, createElivationImage } from "../../../utils/DtedOperations";
import 'leaflet/dist/leaflet.css';
import L, { Marker, type LatLngBoundsExpression, type LatLngExpression, type LeafletMouseEvent } from 'leaflet';
import { useMissionPkgContext } from "../../../App";
import { MapPin, CircleX } from 'lucide-react';
import { renderToStaticMarkup } from "react-dom/server";

// icons constants
//
const iconHeight = 32; // pixels
const iconWidth = 32; // px

const iconX = iconWidth / 2; // middle
const iconY = iconHeight;    // exactly on top of click

// create rescue point custom icon 
//
const rescueIcon = L.divIcon({
    html: renderToStaticMarkup(
        <MapPin
            size={iconHeight}
            fill="#8c22c5" // solid fill color
            color="#520e74" // border color
            strokeWidth={2}
            style={{ filter: 'drop-shadow(0 2px 3px rgba(0, 0, 0, 0.4))' }}
        />
    ),
    className: '', // removes Leaflet's default white square background
    iconSize: [iconWidth, iconHeight],
    iconAnchor: [iconX, iconY] // bottom center tip touches the click point
});

// create enemy point custom icon
//
const enemyIcon = L.divIcon({
    html: renderToStaticMarkup(
        <CircleX
            size={iconHeight}
            fill="#c52256" // solid fill color
            color="#740e0e" // border color
            strokeWidth={2}
            style={{ filter: 'drop-shadow(0 2px 3px rgba(0, 0, 0, 0.4))' }}
        />
    ),
    className: '', // removes Leaflet's default white square background
    iconSize: [iconWidth, iconHeight],
    iconAnchor: [iconX, iconY]
});

export interface ElevationMapProps {
    demListenerUrl: string,
    demFile: string
}

// --- leafleat map creating constants ---
const IsraelLat = 31.5;
const IsraelLon = 35.0;
const IsraelZoom = 9;

export default function ElevationMap({ demListenerUrl, demFile }: ElevationMapProps) {

    const { pkg, updatePkg } = useMissionPkgContext(); // access mission package context

    const divRef = useRef<HTMLDivElement | null>(null); // div container ref

    // leafleat map and img overlay refs
    // (useRef instead of useState so it doesnt trigger re-renders)
    //
    const mapRef = useRef<L.Map | null>(null); // holds the leafleat Map object
    const imgOverlayRef = useRef<L.ImageOverlay | null>(null); // holds the image layer

    // effect to create the map on the first ever render
    //
    useEffect(() => {
        if (!divRef.current || mapRef.current) return;

        // create the map centered on israel,
        // and set the map ref
        //
        const map = L.map(divRef.current, {
            attributionControl: false, // removes the "Leaflet" watermark
            maxBoundsViscosity: 1.0, // wall at the map borders so no drag to gray area
            zoomSnap: 0, // allows exact zoom so there is no gray
            zoomDelta: 0.5, // smooth +/- button zoom
        }).setView([IsraelLat, IsraelLon], IsraelZoom);
        mapRef.current = map;

        // cleanup: reset everything
        //
        return () => {
            map.remove();
            mapRef.current = null;
            imgOverlayRef.current = null;
        };
    }, []);

    useEffect(() => {
        async function loadElevationModel() {
            if (!mapRef.current) return;

            // convert the DEM file bytes string into an Array Buffer
            //
            const fileBytes: ArrayBuffer = await getDtedBytes(demListenerUrl);
            if (!mapRef.current) return; // re-check in case use clicked mid load

            const { ogLat, ogLon, rows, cols } = pullOriginAndDimensions(fileBytes);
            const { minElevation, maxElevation, elevationArr } = getElevationsData(fileBytes, rows, cols);

            // create the elevation colored image url
            //
            const elevationImgUrl: string = createElivationImage(elevationArr, minElevation, maxElevation, rows, cols);
            const map = mapRef.current; // get map object

            // set map bounds.
            // every .dt2 tile spans exactly 1 degree x 1 degree, 
            // so the 2nd bound corner is always +1 on both lat & lon
            //
            const mapBounds: L.LatLngBoundsExpression = [
                [ogLat, ogLon],
                [ogLat + 1, ogLon + 1]
            ];

            // set img overlay, rescue point, and bind map
            // 
            imgOverlayRef.current = setImgOverlay(map, elevationImgUrl, imgOverlayRef.current, mapBounds);
            bindMapBorders(map, mapBounds);
        }
        loadElevationModel(); // execute function

    }, [demListenerUrl, demFile]);

    // effect to add click handler to the map 
    //
    useEffect(() => {
        if (!mapRef.current) return;

        function onMapClick(e: LeafletMouseEvent) {
            // set the click as the rescue point
            updatePkg('rescuePoint', { x: e.latlng.lat, y: e.latlng.lng });
        }
        function onMapRightClick(e: LeafletMouseEvent) {
            // set the click as the hostile point
            updatePkg('hostilePoints', [...(pkg.hostilePoints ?? []), { x: e.latlng.lat, y: e.latlng.lng }]);
        }

        // set click handlers
        const map: L.Map = mapRef.current;
        map.on('click', onMapClick);
        map.on('contextmenu', onMapRightClick);

        // remove click handlers on re-render
        return () => {
            map.off('click', onMapClick);
            map.off('contextmenu', onMapRightClick);
        };
    }, [pkg.hostilePoints]);

    // effect to add rescue point marker whenever the 
    // rescue point changes
    //
    useEffect(() => {
        const map = mapRef.current;
        const rescuePoint = pkg.rescuePoint;

        if (!map || !rescuePoint) return;

        // create icon for the marker
        // const markerIcon = new LeafIcon();

        // add marker to map
        const marker = new Marker([rescuePoint?.x, rescuePoint?.y], { icon: rescueIcon }).addTo(map);

        // remove marker when rescue point is deleted
        return () => {
            marker.remove();
        };
    }, [pkg.rescuePoint]);

    // effect to map all the hostile points to the elevation map
    //
    useEffect(() => {
        const map = mapRef.current;
        const hostiles = pkg.hostilePoints;
        if (!map || !hostiles) return;

        // map all the hostile points to markers
        //
        const markers: Marker[] = [];

        hostiles.forEach(point => {
            markers.push(new Marker([point.x, point.y], { icon: enemyIcon }).addTo(map));
        });

        // remove markers on re-render
        return () => {
            markers.forEach(marker => {
                marker.remove();
            });
        };
    }, [pkg.hostilePoints]);

    return (
        <div ref={divRef} style={{ 'width': '100%', 'height': '100%' }} />
    );
}

// --- map helpers ---

// helper to set the elevation image overlay on the map
//
function setImgOverlay(
    map: L.Map,
    elevationImgUrl: string,
    imgOverlay: L.ImageOverlay | null,
    mapBounds: LatLngBoundsExpression
): L.ImageOverlay {
    // set the image overlay on the map object and bind the map
    //
    imgOverlay?.remove(); // remove prev img overlay just in case
    return imgOverlay = L.imageOverlay(elevationImgUrl, mapBounds).addTo(map);
}

// helper to bind the leaflet map to the elevation map
// image borders
//
function bindMapBorders(map: L.Map, mapBounds: LatLngExpression[]) {

    // set the exact zoom to fill the whole window
    //
    const boundsObj = L.latLngBounds(mapBounds);
    const coverZoom = map.getBoundsZoom(boundsObj, true);

    map.setMinZoom(coverZoom); // can't zoom out into gray space
    map.setMaxBounds(boundsObj); // can't drag past any of the 4 edges
    map.setView(boundsObj.getCenter(), coverZoom); // center & fill immediately
}