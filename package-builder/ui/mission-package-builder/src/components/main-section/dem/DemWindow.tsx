import '../../../styles/main-section/dem-section/dem.css';
import { FolderPlusCorner } from 'lucide-react';
import { Trash } from 'lucide-react';
import { Map } from 'lucide-react';
import { useRef, type ChangeEvent } from 'react';
import { useMissionPkgContext } from '../../../App';
import ElevationMap from './ElevationMap';
import RescueInput from './rescue/RescueInput';
import HostilesInput from './hostiles/HostilesInput';

export default function DemWindow() {

    // invisible file input html tag reference
    //
    const fileInputRef = useRef<HTMLInputElement | null>(null);

    const { pkg, updatePkg } = useMissionPkgContext(); // access mission package context
    const demFile: File | null = pkg.demFile;

    // file input handler
    //
    const handleFileInput = (event: ChangeEvent<HTMLInputElement>) => {

        // check if valid file
        //
        const file: File | undefined = event.target.files?.[0];
        if (!file) return;

        updatePkg('demFile', file); // set new file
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
                        }}>
                            <Trash className="icon clear-map" />
                        </button>
                    }

                </div>

                <div className={`dem-window ${demFile ? 'filled' : 'empty'}`}>

                    {demFile && <ElevationMap demFile={demFile} />}

                    {!demFile &&
                        <div className='missing-map-container'>
                            <input
                                ref={fileInputRef}
                                type='file'
                                accept='.dt2'
                                style={{ display: 'none' }}
                                onChange={(event) => handleFileInput(event)} />

                            <button className='folder-btn' onClick={() => fileInputRef.current?.click()}>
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