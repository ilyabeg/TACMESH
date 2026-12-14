import { useState } from 'react';
import '../../../styles/main-section/parameters-section/scenarioParameters.css';

export default function ScenarioParameters() {

    // protocol state
    //
    const [protocol, setProtocol] = useState<'PRoPHET' | 'Epidemic'>('PRoPHET');

    return (
        <div className='params-section-container'>

            <div className="body-title-container">
                <h2 className="body-title">Scenario Parameters Configuration</h2>
            </div>

            {/* main params window section */}
            <div className='params-container'>

                {/* top header area */}
                <div className='params-header-container'>

                    {/* titles on the left */}
                    <div className='params-titles-container'>
                        <div className='main-title-wrapper'>

                            <span className='params-title'>
                                Scenario Parameters
                            </span>

                            <span className='optional-box'>
                                OPTIONAL
                            </span>

                        </div>

                        <span className='params-subtitle'>
                            Virtual radio & routing protocol settings
                        </span>
                    </div>

                    {/* reset btn on the right */}
                    <button className='params-reset-btn'>
                        Reset Defaults
                    </button>

                </div>

                {/* main setting area bellow header */}
                <div className='params-setting-container'>

                    {/* left routing setting */}
                    <div className='routing-setting-container'>

                        <span className='params-settings-title'>
                            ROUTING & TIMING
                        </span>

                        {/* routing protocol setting */}
                        <div className='routing-protocol-wrapper'>
                            <span className='params-settings-subtitle'>
                                Routing Protocol
                            </span>
                        </div>

                        {/* protocol switch */}
                        <div className='protocol-switch-container'>
                            <button
                                className={`protocol-switch-btn ${protocol === 'PRoPHET' ? 'active' : ''}`}
                                onClick={() => setProtocol('PRoPHET')}>
                                PRoPHET
                            </button>

                            <button
                                className={`protocol-switch-btn ${protocol === 'Epidemic' ? 'active' : ''}`}
                                onClick={() => setProtocol('Epidemic')}>
                                Epidemic
                            </button>
                        </div>

                        {/* heartbeat interval */}
                        <div className='setting-container'>

                            <span className='params-settings-subtitle'>
                                Heartbeats Interval
                            </span>

                            <div className='input-wrapper'>
                                <input className='heartbeats-input' type='number' placeholder='e.g. 5000' />
                                <span className='input-units'>ms</span>
                            </div>

                        </div>

                        {/* max hops */}
                        <div className='setting-container'>

                            <span className='params-settings-subtitle'>
                                Max Packet Hops
                            </span>

                            <div className='input-wrapper'>
                                <input className='hops-input' type='number' placeholder='e.g. 256' />
                                <span className='input-units'>hops</span>
                            </div>

                        </div>

                        {/* packet buffer cap */}
                        <div className='setting-container'>

                            <span className='params-settings-subtitle'>
                                Store-and-Carry Buffer Capacity
                            </span>

                            <div className='input-wrapper'>
                                <input className='heartbeat-input' type='number' placeholder='e.g. 128' />
                                <span className='input-units'>pkts</span>
                            </div>

                        </div>

                    </div>

                    {/* middle divider line */}
                    <div className='params-middle-divider' />

                    {/* right radio setting */}
                    <div className='radio-setting-container'>

                        <span className='params-settings-title'>
                            RADIO CONFIGURATIONS
                        </span>

                    </div>

                </div>
            </div>

        </div>
    );
}