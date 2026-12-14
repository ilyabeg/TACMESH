import '../../styles/main-section/missionId.css';

export default function MissionId() {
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
                    <input className='id-input' placeholder='e.g. Operation-Ramon-Pack-01/01/27' />
                </div>

                <button className='clear-id-btn'>
                    Clear
                </button>
            </div>

        </div>
    );
}