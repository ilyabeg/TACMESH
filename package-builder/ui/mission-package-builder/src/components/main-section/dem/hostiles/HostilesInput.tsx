import { useMissionPkgContext } from "../../../../App";
import '../../../../styles/main-section/dem-section/point-inputs/pointInput.css';
import { Info } from 'lucide-react';

export default function HostilesInput() {

    const { pkg, updatePkg } = useMissionPkgContext(); // access package context

    return (
        <div className='point-input-container'>

            {(pkg.hostilePoints !== null && pkg.hostilePoints.length === 0) &&
                <div className='requirement-box'>
                    <span className='requirement-text optional'>
                        OPTIONAL
                    </span>
                </div>
            }

            <span className='point-input-title'>
                Hostile Points
            </span>

            <div className='point-input-display-container'>
                <span className="point-display-text">{pkg.hostilePoints?.length} Set</span>
            </div>

            {(pkg.hostilePoints !== null && pkg.hostilePoints.length > 0) &&
                <button
                    className='btn-container'
                    style={{ 'height': '29px' }}
                    onClick={() => updatePkg('hostilePoints', [])}>
                    Reset
                </button>
            }

            {(pkg.hostilePoints !== null && pkg.hostilePoints.length === 0) &&
                <div className='point-input-info-container'>
                    <Info className="icon info" />
                    <span className="info-text bold">RIGHT CLICK</span>
                    <span className="info-text">anywhere on the map to add a hostile point</span>
                </div>
            }

        </div >
    );
}