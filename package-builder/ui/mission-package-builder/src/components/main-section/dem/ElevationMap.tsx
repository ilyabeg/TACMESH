import { useEffect, useRef } from "react";
import { getDtedBytes, pullOriginAndDimensions, getElevationsData, createElivationImage } from "../../../utils/DtedOperations";
import 'leaflet/dist/leaflet.css';
import L from 'leaflet';

export interface ElevationMapProps {
    demFile: File
}

// --- leafleat map creating constants ---
const IsraelLat = 31.5;
const IsraelLon = 35.0;
const IsraelZoom = 9;

export default function ElevationMap({ demFile }: ElevationMapProps) {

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

            // pull all file info
            //
            const fileBytes: ArrayBuffer = await getDtedBytes(demFile);
            const { ogLat, ogLon, rows, cols } = pullOriginAndDimensions(fileBytes);
            const { minElevation, maxElevation, elevationArr } = getElevationsData(fileBytes, rows, cols);

            // create the elevation colored image url
            //
            const elevationImgUrl: string = createElivationImage(elevationArr, minElevation, maxElevation, rows, cols);

            const map = mapRef.current; // get map object
            if (!map) return;

            // set map bounds.
            // every .dt2 tile spans exactly 1 degree x 1 degree, 
            // so the 2nd bound corner is always +1 on both lat & lon
            //
            const mapBounds: L.LatLngBoundsExpression = [
                [ogLat, ogLon],
                [ogLat + 1, ogLon + 1]
            ];

            // set the image overlay on the map object and bind the map
            //
            imgOverlayRef.current?.remove(); // remove prev img overlay just in case
            imgOverlayRef.current = L.imageOverlay(elevationImgUrl, mapBounds).addTo(map);

            // set the exact zoom to fill the whole window
            //
            const boundsObj = L.latLngBounds(mapBounds);
            const coverZoom = map.getBoundsZoom(boundsObj, true);

            map.setMinZoom(coverZoom); // can't zoom out into gray space
            map.setMaxBounds(boundsObj); // can't drag past any of the 4 edges
            map.setView(boundsObj.getCenter(), coverZoom); // center & fill immediately
        }
        // execute function
        loadElevationModel();

    }, [demFile]);

    return (
        <div ref={divRef} style={{ 'width': '100%', 'height': '100%' }} />
    );
}