import { useMissionPkgContext } from "../../../../App";
import '../../../../styles/main-section/dem-section/point-inputs/pointInput.css';
import { Info } from 'lucide-react';

export default function RescueInput() {

    const { pkg, updatePkg } = useMissionPkgContext(); // access mission package context
    const rescuePoint = pkg.rescuePoint;

    return (
        <div className='point-input-container'>

            {!rescuePoint &&
                <div className='requirement-box mandatory'>
                    <span className="requirement-text mandatory">MANDATORY</span>
                </div>
            }
            <span className="point-input-title">Rescue Point S</span>

            <div className='point-input-display-container'>
                <span className="point-display-text">(x,y):</span>
                <span className="point-display-text val">{!rescuePoint ? 'Unbound' : `${rescuePoint.x.toFixed(5)},${rescuePoint.y.toFixed(5)}`}</span>
            </div>

            {!rescuePoint &&
                <div className='point-input-info-container'>
                    <Info className="icon info" />
                    <span className="info-text">Click anywhere on the map to add the Rescue Point</span>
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