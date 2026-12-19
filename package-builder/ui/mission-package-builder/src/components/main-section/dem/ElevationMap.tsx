import { getDtedBytes, pullOriginAndDimensions, getElevationsData, getElevationPercentage } from "../../../utils/DtedOperations";
import '../../../styles/main-section/dem-section/elevationShades.css';

export interface ElevationMapProps {
    demFile: File
}

export default async function ElevationMap({ demFile }: ElevationMapProps) {

    // pull file info
    //
    const fileBytes: ArrayBuffer = await getDtedBytes(demFile);
    const { ogLat, ogLon, rows, cols } = pullOriginAndDimensions(fileBytes);
    const { minElevation, maxElevation, elevationArr } = getElevationsData(fileBytes, rows, cols);

    return (
        <>
            {
                elevationArr.map(elevation => (
                    <div>

                    </div>
                ))
            }
        </>
    );
}