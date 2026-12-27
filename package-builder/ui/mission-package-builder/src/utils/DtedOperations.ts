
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
export function getDtedBytes(fileBytesString: string): ArrayBuffer {

    // decode the base64 dted file bytes string into a binary string
    // where each char is a byte between 0-255 of the original value
    //
    const binaryBytes = atob(fileBytesString);

    // create the array buffer the size of the bytes
    //
    const dtedBytes = new Uint8Array(binaryBytes.length);

    // set each byte in the binary srting in the byte array
    //
    for (let i = 0; i < binaryBytes.length; i++) {
        dtedBytes[i] = binaryBytes.charCodeAt(i);
    }
    return dtedBytes.buffer;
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

// rgba shades based on css
//
type Rgba = [number, number, number, number];
const ElevationShades: Rgba[] = [
    [178, 245, 255, 255], // --sh-0p
    [54, 1, 145, 255], // --sh-10p
    [65, 83, 253, 255], // --sh-20p
    [39, 226, 229, 255], // --sh-30p
    [49, 206, 119, 255], // --sh-40p
    [77, 255, 57, 255], // --sh-50p
    [255, 241, 39, 255], // --sh-60p
    [251, 132, 14, 255], // --sh-70p
    [209, 72, 23, 224], // --sh-80p
    [221, 2, 2, 204], // --sh-90p
    [150, 3, 3, 204], // --sh-100p
];

// keeps the shade percents in the array range
//
const MinShadeIndx = 0;
const MaxShadeIndx = 10;

// method to iterate through the elevation array and turn it into 
// an image with the elevation shadess
//
export function createElivationImage(
    elevationArr: Int16Array,
    minElevation: number,
    maxElevation: number,
    rows: number,
    cols: number
): string {

    // create canvas element
    //
    const canvas = document.createElement('canvas');
    canvas.height = rows;
    canvas.width = cols;

    // get the canvas context & img data to paint on
    //
    const ctx = canvas.getContext('2d');
    if (!ctx) throw new Error('Could not get 2D canvas context');

    // creates an empty pixel buffer the size of the map
    const imgData = ctx.createImageData(cols, rows);

    for (let i = 0; i < elevationArr.length; i++) {

        const elevation = elevationArr[i];
        const pixelStart = i * 4;

        // light bg for missing data (0% shade)
        if (elevation === MissingPlaceHolder) {
            imgData.data[pixelStart + 3] = 0;
            continue;
        }

        // get elevation percentage, shade array index and 
        // corrisponding elevation shade
        //
        const percentage = getElevationPercentage(elevation, minElevation, maxElevation);

        // keep between 0-10
        const shadeIndex = Math.min(
            MaxShadeIndx,
            Math.max(
                MinShadeIndx,
                Math.round(percentage / 10)
            )
        );
        const [r, g, b, a]: Rgba = ElevationShades[shadeIndex];

        // write the colors to the raw canvas imgData pixels
        //
        imgData.data[pixelStart] = r;
        imgData.data[pixelStart + 1] = g;
        imgData.data[pixelStart + 2] = b;
        imgData.data[pixelStart + 3] = a;
    }
    // write the image data at 0,0 on the canvas (top left corner)
    //
    ctx.putImageData(imgData, 0, 0);
    return canvas.toDataURL('image/png'); // return image for leafleat 
}