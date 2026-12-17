import { useState } from 'react';
import '../../../styles/main-section/parameters-section/scenarioParameters.css';
import { useMissionPkgContext } from '../../../App';
import { DefaultScenarioParams, ScenarioParamsConstants, type ScenarioParameters } from '../../../../types/ScenarioParameters';

export default function ScenarioParameters() {

    const { pkg, updatePkg, updateScenarioParams } = useMissionPkgContext(); // use mission package context
    const scenarioParams: ScenarioParameters = pkg.scenarioParams ?? DefaultScenarioParams;

    // state to hold a number and change it on reset to 
    // make react re-render all input tags on a reset click
    //
    const [resetKey, setResetKey] = useState<number>(0);

    // reset click handler
    //
    const onReset = () => {
        // reset params to defaults
        updatePkg('scenarioParams', DefaultScenarioParams);

        // reset inputs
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
                                className={`protocol-switch-btn ${scenarioParams.routingProtocol === ScenarioParamsConstants.PRoPHET ? 'active' : ''}`}
                                onClick={() => updateScenarioParams('routingProtocol', ScenarioParamsConstants.PRoPHET)}>
                                PRoPHET
                            </button>

                            <button
                                className={`protocol-switch-btn ${scenarioParams.routingProtocol === ScenarioParamsConstants.Epidemic ? 'active' : ''}`}
                                onClick={() => updateScenarioParams('routingProtocol', ScenarioParamsConstants.Epidemic)}>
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
                                    placeholder={`e.g. ${ScenarioParamsConstants.DEF_HEARTBEATS}`}
                                    min={ScenarioParamsConstants.MIN_HEARTBEATS}
                                    max={ScenarioParamsConstants.MAX_HEARTBEATS}
                                    onChange={(e) => updateScenarioParams('heartbeatsDelay', e.target.value === '' ? ScenarioParamsConstants.DEF_HEARTBEATS : Number(e.target.value))} />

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
                                    placeholder={`e.g. ${ScenarioParamsConstants.MAX_HOPS}`}
                                    min={ScenarioParamsConstants.MIN_HOPS}
                                    max={ScenarioParamsConstants.MAX_HOPS}
                                    onChange={(event) => updateScenarioParams('maxPacketHops', event.target.value === '' ? ScenarioParamsConstants.MAX_HOPS : Number(event.target.value))} />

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
                                    placeholder={`e.g. ${ScenarioParamsConstants.MAX_CAP}`}
                                    min={ScenarioParamsConstants.MIN_CAP}
                                    max={ScenarioParamsConstants.MAX_CAP}
                                    onChange={event => updateScenarioParams('packetBufferCap', event.target.value === '' ? ScenarioParamsConstants.MAX_CAP : Number(event.target.value))} />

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
                                    min={ScenarioParamsConstants.MIN_RANGE}
                                    max={ScenarioParamsConstants.MAX_RANGE}
                                    value={scenarioParams.maxRadioRange}
                                    onChange={(event) => updateScenarioParams('maxRadioRange', event.target.value === '' ? ScenarioParamsConstants.DEFAULT_RANGE : Number(event.target.value))}
                                />

                                {/* range indicators */}
                                <div className='range-thresholds-wrapper'>
                                    <span className='range-threshold'>{ScenarioParamsConstants.MIN_RANGE}m</span>
                                    <span className='range-threshold'>{ScenarioParamsConstants.MAX_RANGE}m</span>
                                </div>
                            </div>

                            {/* range input */}
                            <div className='input-wrapper' style={{ 'width': '75px' }}>
                                <input
                                    type="number"
                                    min={ScenarioParamsConstants.MIN_RANGE}
                                    max={ScenarioParamsConstants.MAX_RANGE}
                                    onChange={(event) => updateScenarioParams('maxRadioRange', event.target.value === '' ? ScenarioParamsConstants.DEFAULT_RANGE : Number(event.target.value))}
                                    placeholder={`${scenarioParams.maxRadioRange}`} />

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
                                        min={ScenarioParamsConstants.MIN_DELAY}
                                        max={ScenarioParamsConstants.MAX_DELAY - 1}
                                        onChange={(event) => updateScenarioParams('packetDelayRange', {
                                            ...scenarioParams.packetDelayRange,
                                            min: event.target.value === '' ? ScenarioParamsConstants.MIN_DELAY : Number(event.target.value),
                                        })}
                                        placeholder={`${ScenarioParamsConstants.MIN_DELAY}`} />

                                    <span className='input-units'>ms</span>
                                </div>

                                <span className='params-settings-subtitle' style={{ 'margin': '0 4px' }}>
                                    -
                                </span>

                                <div className='input-wrapper' style={{ 'width': '75px' }}>
                                    <input
                                        type='number'
                                        min={scenarioParams.packetDelayRange.min + 1}
                                        max={ScenarioParamsConstants.MAX_DELAY}
                                        onChange={(event) => updateScenarioParams('packetDelayRange', {
                                            ...scenarioParams.packetDelayRange,
                                            max: event.target.value === '' ? ScenarioParamsConstants.MAX_DELAY : Number(event.target.value)
                                        })}
                                        placeholder={`${ScenarioParamsConstants.MAX_DELAY}`} />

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