import '../../../styles/main-section/dem-section/dem.css';
import { FolderPlusCorner } from 'lucide-react';
import { Map } from 'lucide-react';
import { useRef, useState, type ChangeEvent } from 'react';

export default function DemWindow() {

    // invisible file input html tag reference
    //
    const fileInputRef = useRef<HTMLInputElement | null>(null);

    // dem file state
    //
    const [demFile, setDemFile] = useState<File | null>(null);

    // file input handler
    //
    const handleFileInput = (event: ChangeEvent<HTMLInputElement>) => {

        // check if valid file
        //
        const file: File | undefined = event.target.files?.[0];
        if (!file) return;

        setDemFile(demFile);
    }

    return (
        <div>
            <div className="body-title-container">
                <h2 className="body-title">Digital Elevation Model</h2>
            </div>

            <div className="dem-section-container">
                <div className="dem-title-container">
                    <Map className='icon dem-map' />

                    <span className='dem-title'>
                        Terrain DEM Preview - Rescue Point S & Hostile Viewshed
                    </span>
                </div>

                <div className={`dem-window ${demFile ? 'filled' : 'empty'}`}>

                    {!demFile &&
                        <div className='missing-map-container'>
                            <input
                                ref={fileInputRef}
                                type='file'
                                accept='.dt*'
                                style={{ display: 'none' }}
                                onChange={(event) => handleFileInput(event)} />

                            <button className='folder-btn' onClick={() => fileInputRef.current?.click()}>
                                <FolderPlusCorner className="icon folder" />
                            </button>

                            <span className='dem-window-msg'>
                                Upload .dted File
                            </span>
                        </div>
                    }

                </div>
            </div>
        </div>
    );
}