import { useContext, useRef } from 'react';
import '../../styles/main-section/missionId.css';
import { MissionPkgContext } from '../../App';

export default function MissionId() {

    const pkgContext = useContext(MissionPkgContext); // use the package context
    const inputRef = useRef<HTMLInputElement>(null); // input tag ref

    // clear click handler
    //
    const handleClear = () => {
        pkgContext?.updatePkg('missionId', ''); // update mission package

        // clear input tag
        //
        if (!inputRef.current) return;
        inputRef.current.value = '';
    }

    return (
        <div className="mission-id-section-container">

            <div className="body-title-container">
                <h2 className="body-title">Mission Identifier</h2>
            </div>

            <div className="input-section-container">
                <span className='input-text'>
                    Input Mission Package Identifier:
                </span>

                <div className='id-input-wrapper'>
                    <input
                        ref={inputRef}
                        className='id-input'
                        placeholder='e.g. Operation-Ramon-Pack-01/01/27'
                        onBlur={(e) => pkgContext?.updatePkg('missionId', e.target.value)} />
                </div>

                <button className='clear-id-btn' onClick={handleClear}>
                    Clear
                </button>
            </div>

        </div >
    );
}