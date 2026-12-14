import { useState } from 'react';
import '../../../styles/main-section/parameters-section/scenarioParameters.css';

export default function ScenarioParameters() {

    // protocol state
    //
    const [protocol, setProtocol] = useState<'PRoPHET' | 'Epidemic'>('PRoPHET');

    // constant radio range parameters
    //
    const MIN_RANGE = 150;
    const MAX_RANGE = 400;

    const DEFAULT_RANGE = 250;
    const [range, setRange] = useState<number>(DEFAULT_RANGE);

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
                        <span className='params-settings-subtitle'>
                            Routing Protocol
                        </span>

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

                        {/* max radio range */}
                        <span className='params-settings-subtitle'>
                            Max Radio Communication Range
                        </span>

                        <div className='radio-range-container'>

                            <div className='slidebar-wrapper'>

                                {/* slidebar */}
                                <input
                                    type="range"
                                    className="range-slidebar"
                                    min={MIN_RANGE}
                                    max={MAX_RANGE}
                                    value={range}
                                    onChange={(event) => setRange(Number(event.target.value))}
                                />

                                {/* range indicators */}
                                <div className='range-thresholds-wrapper'>
                                    <span className='range-threshold'>150m</span>
                                    <span className='range-threshold'>400m</span>
                                </div>
                            </div>

                            {/* range input */}
                            <div className='input-wrapper' style={{ 'width': '75px' }}>
                                <input className='hops-input' type="number"
                                    min={MIN_RANGE}
                                    max={MAX_RANGE}
                                    value={range}
                                    onChange={(e) => setRange(Number(e.target.value))} />

                                <span className='input-units'>m</span>
                            </div>

                        </div>

                        {/* packet delay */}
                        <div className='setting-container'>

                            <span className='params-settings-subtitle'>
                                Simulated Packet Delay
                            </span>

                            <div className='packet-delay-input-wrapper'>
                                <div className='input-wrapper' style={{ 'width': '75px' }}>
                                    <input className='hops-input' type='number' />
                                    <span className='input-units'>ms</span>
                                </div>

                                <span className='params-settings-subtitle' style={{ 'margin': '0 4px' }}>
                                    -
                                </span>

                                <div className='input-wrapper' style={{ 'width': '75px' }}>
                                    <input className='hops-input' type='number' />
                                    <span className='input-units'>ms</span>
                                </div>
                            </div>

                        </div>

                    </div>

                </div>
            </div>

        </div>
    );
}