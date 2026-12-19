
// utilities file for operations regarding the dted
// file and other DEM calculations

// --- constants ---

const StartIndex = 0;
const BaseDec = 10;

// .dt2 files have a specified layout. each field start and end indicies
// in bytes is documented in the official format layout
//
const UhlEnd = 80; // UHL header bytes end at byte index 80

// origin longitude
const OriginLonStart = 4;
const OriginLonEnd = 7;

// origin lon sign
const OgLonSignIndx = 11;

// origin latitude
const OriginLatStart = 12;
const OriginLatEnd = 15;

// origin lat sign
const OgLatSignIndx = 19;

// columns in the grid
const ColStart = 47;
const ColEnd = 51;

// rows in the grid
const RowStart = 51;
const RowEnd = 55;

// actual elevation data start index
const DataStart = 3428;


// --- dted opertaions methods ---

// method to get the dted file bytes
//
export async function getDtedBytes(dtedFile: File): Promise<ArrayBuffer> {

    if (!dtedFile.name.toLowerCase().endsWith('.dt2'))
        throw new Error('The provided file must be a .dt2 file.');

    // get the binary bytes of the dted file
    //
    const fileBytes: ArrayBuffer = await dtedFile.arrayBuffer();
    return fileBytes;
}

// method to get the User Header Label (UHL) from
// the dted file (first 80 bytes by specification)
//
export function getUHL(fileBytes: ArrayBuffer) {

    // validate byte array before slicing
    //
    if (fileBytes.byteLength < UhlEnd)
        throw new Error('Invalid dted file bytes provided.');

    // decode the binary UHL bytes using ascii encoding
    // 
    return new TextDecoder('ascii').decode(
        new Uint8Array(fileBytes, StartIndex, UhlEnd)
    );
}

// method to pull the origin point and the DEM map 
// dimensions (rows & cols)
//
export function pullOriginAndDimensions(fileBytes: ArrayBuffer) {

    const uhl = getUHL(fileBytes); // get UHL

    // slice data via indecies
    //
    let ogLon = parseInt(uhl.slice(OriginLonStart, OriginLonEnd), BaseDec);
    let ogLat = parseInt(uhl.slice(OriginLatStart, OriginLatEnd), BaseDec);
    const cols = parseInt(uhl.slice(ColStart, ColEnd), BaseDec);
    const rows = parseInt(uhl.slice(RowStart, RowEnd), BaseDec);

    // turn the origin point sign depending on the hemisphere.
    // dted files mark points with a letter at the end, for example: N = North
    // if a point is at 31W, it's sign supposed to be negative.
    //
    if (uhl[OgLonSignIndx] === 'W') ogLon = -1 * ogLon;
    if (uhl[OgLatSignIndx] === 'S') ogLat = -1 * ogLat;

    return { ogLon, ogLat, cols, rows }; // return all pulled data
}

// --- elevation data constants ---

// missing data in a dted file is stored as all 1's byte
const MissingData = 0xffff;
export const MissingPlaceHolder = -30000; // impossible value to replace missing data in the dt2 file 

// sign bit mask to get elevation byte sign
const SignMask = 0x8000;

// mask to pull the raw data byte and exclude the sign bit
const DataMask = 0x7fff; // (0111 1111 1111 1111)

// each row contains 8 bytes of a row header at the beginning,
// and another 4 bytes checksum in the end
//
const RowHeaderBytes = 8;
const RowChecksumBytes = 4;

// method to get the elevations data in a byte array, with also 
// the minimum and maximum elevations
//
export function getElevationsData(fileBytes: ArrayBuffer, rows: number, cols: number) {
    // final elevation array result SIGNED! (each elevation 2 bytes)
    //
    const elevationArr: Int16Array = new Int16Array(rows * cols);
    let arrIndex = 0;
    const rawBytes = new DataView(fileBytes); // create dataview from the file bytes

    // each row size data is specified:
    // | 8b header | rows * 2b (each elevation data) | 4b checksum |
    //
    const rowSize = RowHeaderBytes + rows * 2 + RowChecksumBytes;
    let minElevation = Infinity, maxElevation = -Infinity;

    // iterate through all file elevaion data bytes
    //
    for (let mapRow = 0; mapRow < rows; mapRow++) {
        for (let mapCol = 0; mapCol < cols; mapCol++) {

            const dtedRowStart = getDtedRowStart(mapCol, rowSize); // calculate the dted row start index
            const dtedCol = (rows - 1) - mapRow; // get the dted column index for the map value

            // get the raw elevation bytes from the dted row starting index
            const rawVal = getRawVal(rawBytes, dtedRowStart, dtedCol);

            // set a placeholder for missing data
            if (rawVal === MissingData) {
                elevationArr[arrIndex++] = MissingPlaceHolder;
                continue;
            }
            // determine byte sign. if 1, flip sign of the raw byte
            // to make negative
            //
            const elevation = (rawVal & SignMask) ? -(rawVal & DataMask) : rawVal;

            // check for min or max
            if (elevation < minElevation) minElevation = elevation;
            if (elevation > maxElevation) maxElevation = elevation;

            elevationArr[arrIndex++] = elevation; // add elevation to array
        }
    }
    return { minElevation, maxElevation, elevationArr };
}

// --- indexing helpers ---

// helper for calculating start index for the dted row.
//
// DataStart = the elevation bytes start in the file's byte array.
// (row * rowSize) skips the previous rows read.
// RowHeaderBytes skips the current rows own header bytes.
//
const getDtedRowStart = (row: number, rowSize: number) => DataStart + (row * rowSize) + RowHeaderBytes;

// helper to get the raw bytes value from the dted file bytes array of the map
//
// pulls the raw bytes as BIG ENDIAN (little endian = false).
// each elevation data starts at +2 offset because each data takes 2 bytes
//
const getRawVal = (
    rawBytes: DataView<ArrayBuffer>,
    dtedRowStart: number,
    dtedCol: number
) => rawBytes.getUint16(dtedRowStart + (dtedCol * 2), false);

// ------------------------

// method to get the elevation height percentage from
// the span of the total elevation
//
export function getElevationPercentage(
    elevation: number,
    minElevation: number,
    maxElevation: number
): number {
    // get total elevation span/range
    //
    const elevationSpan = maxElevation - minElevation;
    if (elevationSpan === 0) return 0;

    // return percentage
    return ((elevation - minElevation) / elevationSpan) * 100;
}