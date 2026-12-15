import '../../../styles/main-section/dem-section/dem.css';
import { FolderPlusCorner } from 'lucide-react';
import { Map } from 'lucide-react';

export interface DemWindowProps {
    dem: null // tmporarily null until map is loaded
}

export default function DemWindow({ dem }: DemWindowProps) {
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

                <div className={`dem-window ${dem ? 'filled' : 'empty'}`}>

                    {!dem &&
                        <div className='missing-map-container'>
                            <button className='folder-btn'>
                                <FolderPlusCorner className="icon folder" />
                            </button>

                            <span className='dem-window-msg'>
                                Drag and Drop .dem File
                            </span>
                        </div>
                    }

                </div>
            </div>
        </div>
    );
}