import '../../../styles/main-section/dem-section/dem.css';
import { FolderPlusCorner } from 'lucide-react';
import { Trash } from 'lucide-react';
import { Map } from 'lucide-react';
import { useMissionPkgContext } from '../../../App';
import ElevationMap from './ElevationMap';
import RescueInput from './rescue/RescueInput';
import HostilesInput from './hostiles/HostilesInput';
import { sendMessage } from '../../../ipc/ipcHandler';
import { useState } from 'react';

export default function DemWindow() {

    // hold the Digital Elevation Model file bytes
    // request listener url state
    //
    const [demListenerUrl, setDemUrl] = useState<string | null>(null);

    const { pkg, updatePkg } = useMissionPkgContext(); // access mission package context
    const demFile: string | null = pkg.demFile;

    // DEM file select click handler
    //
    const onSelectFile = () => {
        // request dem file from backend via IPC
        //
        async function selectDem() {
            const response = await sendMessage("selectDemFile", null);

            // update package with the file path 
            // and set the file bytes state
            //
            if (response) {
                updatePkg('demFile', response["filePath"]);
                setDemUrl(response["listenerUrl"]);
            }
        }
        selectDem(); // execute function
    }

    return (
        <div>
            <div className="body-title-container">
                <h2 className="body-title">Digital Elevation Model</h2>
            </div>

            {demFile &&
                <div className="map-points-container">
                    {/* rescue point input */}
                    <RescueInput />

                    {/* hostile points input */}
                    <HostilesInput />
                </div>
            }

            <div className="dem-section-container">
                <div className="dem-header-container">

                    <div className='dem-title-container'>
                        <Map className='icon dem-map' />

                        <span className='dem-title'>
                            Terrain DEM Preview - Rescue Point S & Hostile Viewshed
                        </span>
                    </div>

                    {demFile &&
                        <button className='clear-map-btn' onClick={() => {
                            updatePkg('demFile', null);
                            updatePkg('rescuePoint', null);
                            updatePkg('hostilePoints', []);
                            setDemUrl(null);
                        }}>
                            <Trash className="icon clear-map" />
                        </button>
                    }

                </div>

                <div className={`dem-window ${demFile ? 'filled' : 'empty'}`}>

                    {demFile && demListenerUrl && <ElevationMap demListenerUrl={demListenerUrl} demFile={demFile} />}

                    {!demFile &&
                        <div className='missing-map-container'>
                            <button className='folder-btn' onClick={onSelectFile}>
                                <FolderPlusCorner className="icon folder" />
                            </button>

                            <span className='dem-window-msg'>
                                Upload .dt2 File
                            </span>
                        </div>
                    }

                </div>
            </div>
        </div>
    );
}