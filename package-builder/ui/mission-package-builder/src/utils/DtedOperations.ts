
// utilities file for operations regarding the dted
// file and other DEM calculations

// --- constants ---

const StartIndex = 0;
const BaseDec = 10;

// .dt2 files have a specified layout. each field start and end indecies
// in bytes is documented in the official format layout
//
const UhlEnd = 80; // UHL header bytes end at byte index 80

// origin longitude
const OriginLonStart = 4;
const OriginLonEnd = 7;

// origin latitude
const OriginLatStart = 12;
const OriginLatEnd = 15;

// columns in the grid
const ColStart = 47;
const ColEnd = 51;

// rows in the grid
const RowStart = 51;
const RowEnd = 55;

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
// dimentions (rows & cols)
//
export function pullOriginAndDimensions(fileBytes: ArrayBuffer) {

    const uhl = getUHL(fileBytes); // get UHL

    // slice data via indecies
    //
    const ogLon = parseInt(uhl.slice(OriginLonStart, OriginLonEnd), BaseDec);
    const ogLat = parseInt(uhl.slice(OriginLatStart, OriginLatEnd), BaseDec);
    const cols = parseInt(uhl.slice(ColStart, ColEnd), BaseDec);
    const rows = parseInt(uhl.slice(RowStart, RowEnd), BaseDec);

    return { ogLon, ogLat, cols, rows }; // return all pulled data
}
