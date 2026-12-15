import { useState } from 'react';
import '../../../styles/main-section/parameters-section/scenarioParameters.css';

// --- parameters input constants ---

// routing protocol
const DEFAULT_PROTOCOL = 'PRoPHET';

// heartbeats
const MIN_HEARTBEATS = 2000; // in ms
const MAX_HEARTBEATS = 7000; // in ms
const DEF_HEARTBEATS = 5000; // in ms

// hops
const MIN_HOPS = 1;
const MAX_HOPS = 256;

// buffer capacity
const MIN_CAP = 1000;
const MAX_CAP = 4200;

// radio range
const MIN_RANGE = 150;
const MAX_RANGE = 400;
const DEFAULT_RANGE = 250;

// packet delay
const MIN_DELAY = 5;
const MAX_DELAY = 10;

export default function ScenarioParameters() {

    // parameters states
    //
    const [protocol, setProtocol] = useState<'PRoPHET' | 'Epidemic'>(DEFAULT_PROTOCOL);
    const [heartbeatsDelay, setHeartbeatsDelay] = useState<number>(DEF_HEARTBEATS);
    const [hops, setHops] = useState<number>(MAX_HOPS);
    const [bufferCap, setBufferCap] = useState<number>(MAX_CAP);
    const [range, setRange] = useState<number>(DEFAULT_RANGE);
    const [minDelay, setMinDelay] = useState<number>(MIN_DELAY);
    const [maxDelay, setMaxDelay] = useState<number>(MAX_DELAY);

    // state to hold a number and change it on reset to 
    // make react re-render all input tags on a reset click
    //
    const [resetKey, setResetKey] = useState<number>(0);

    // reset click handler
    //
    const onReset = () => {
        setProtocol(DEFAULT_PROTOCOL);
        setHeartbeatsDelay(DEF_HEARTBEATS)
        setHops(MAX_HOPS);
        setBufferCap(MAX_CAP);
        setRange(DEFAULT_RANGE);
        setMinDelay(MIN_DELAY);
        setMaxDelay(MAX_DELAY);
        setResetKey(prevKey => prevKey + 1);
    }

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
                    <button className='params-reset-btn' onClick={onReset}>
                        Reset Defaults
                    </button>

                </div>

                {/* main setting area bellow header */}
                <div className='params-setting-container' key={resetKey}>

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
                                <input
                                    type='number'
                                    placeholder={`e.g. ${DEF_HEARTBEATS}`}
                                    min={MIN_HEARTBEATS}
                                    max={MAX_HEARTBEATS}
                                    onChange={(e) => setHeartbeatsDelay(e.target.value === '' ? DEF_HEARTBEATS : Number(e.target.value))} />

                                <span className='input-units'>ms</span>
                            </div>

                        </div>

                        {/* max hops */}
                        <div className='setting-container'>

                            <span className='params-settings-subtitle'>
                                Max Packet Hops
                            </span>

                            <div className='input-wrapper'>
                                <input
                                    type='number'
                                    placeholder={`e.g. ${MAX_HOPS}`}
                                    min={MIN_HOPS}
                                    max={MAX_HOPS}
                                    onChange={(event) => setHops(event.target.value === '' ? MAX_HOPS : Number(event.target.value))} />

                                <span className='input-units'>hops</span>
                            </div>

                        </div>

                        {/* packet buffer cap */}
                        <div className='setting-container'>

                            <span className='params-settings-subtitle'>
                                Store-and-Carry Buffer Capacity
                            </span>

                            <div className='input-wrapper'>
                                <input
                                    type='number'
                                    placeholder={`e.g. ${MAX_CAP}`}
                                    min={MIN_CAP}
                                    max={MAX_CAP}
                                    onChange={event => setBufferCap(event.target.value === '' ? MAX_CAP : Number(event.target.value))} />

                                <span className='input-units'>pkt</span>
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
                                    onChange={(event) => setRange(event.target.value === '' ? DEFAULT_RANGE : Number(event.target.value))}
                                />

                                {/* range indicators */}
                                <div className='range-thresholds-wrapper'>
                                    <span className='range-threshold'>{MIN_RANGE}m</span>
                                    <span className='range-threshold'>{MAX_RANGE}m</span>
                                </div>
                            </div>

                            {/* range input */}
                            <div className='input-wrapper' style={{ 'width': '75px' }}>
                                <input
                                    type="number"
                                    min={MIN_RANGE}
                                    max={MAX_RANGE}
                                    onChange={(event) => setRange(event.target.value === '' ? DEFAULT_RANGE : Number(event.target.value))}
                                    placeholder={`${DEFAULT_RANGE}`} />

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
                                    <input
                                        type='number'
                                        min={MIN_DELAY}
                                        max={MAX_DELAY - 1}
                                        onChange={(event) => setMinDelay(event.target.value === '' ? MIN_DELAY : Number(event.target.value))}
                                        placeholder={`${MIN_DELAY}`} />

                                    <span className='input-units'>ms</span>
                                </div>

                                <span className='params-settings-subtitle' style={{ 'margin': '0 4px' }}>
                                    -
                                </span>

                                <div className='input-wrapper' style={{ 'width': '75px' }}>
                                    <input
                                        type='number'
                                        min={minDelay + 1}
                                        max={MAX_DELAY}
                                        onChange={(event) => setMaxDelay(event.target.value === '' ? MAX_DELAY : Number(event.target.value))}
                                        placeholder={`${MAX_DELAY}`} />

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