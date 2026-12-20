import { useMissionPkgContext } from "../../../App";
import '../../../styles/main-section/rescue-section/rescueInput.css';
import { Info } from 'lucide-react';

export default function RescueInput() {

    const { pkg, updatePkg } = useMissionPkgContext(); // access mission package context
    const rescuePoint = pkg.rescuePoint;

    return (
        <div className='rescue-point-container'>

            {!rescuePoint &&
                <div className='mandatory-box'>
                    <span className="mandatory-text">MANDATORY</span>
                </div>
            }
            <span className="rescue-point-title">Rescue Point S</span>

            <div className='rescue-point-display'>
                <span className="rescue-axis">(x,y):</span>
                <span className="rescue-axis-val">{!rescuePoint ? 'Unbound' : `${rescuePoint.x.toFixed(5)},${rescuePoint.y.toFixed(5)}`}</span>
            </div>

            {!rescuePoint &&
                <div className='rescue-info-container'>
                    <Info className="icon info" />
                    <span className="rescue-info">Click anywhere on the map to add the Rescue Point</span>
                </div>
            }

            {rescuePoint &&
                <button
                    className="btn-container"
                    style={{ 'height': '29px' }}
                    onClick={() => updatePkg('rescuePoint', null)}>
                    Delete
                </button>
            }

        </div>
    );
}