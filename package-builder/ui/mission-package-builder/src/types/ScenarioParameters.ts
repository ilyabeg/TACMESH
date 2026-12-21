
// --- parameters constants ---

export const ScenarioParamsConstants = {
    // routing protocol
    Epidemic: 'Epidemic',
    PRoPHET: 'PRoPHET',
    DEFAULT_PROTOCOL: 'PRoPHET',

    // heartbeats delay
    MIN_HEARTBEATS: 2000, // in ms
    MAX_HEARTBEATS: 7000, // in ms
    DEF_HEARTBEATS: 5000, // in ms

    // hops
    MIN_HOPS: 1,
    MAX_HOPS: 256,

    // packet buffer capacity
    MIN_CAP: 1000,
    MAX_CAP: 4200,

    // radio range
    MIN_RANGE: 150,
    MAX_RANGE: 400,
    DEFAULT_RANGE: 250,

    // packet delay
    MIN_DELAY: 5,
    MAX_DELAY: 10
} as const;
export type ScenarioParamsConstants = (typeof ScenarioParamsConstants)[keyof typeof ScenarioParamsConstants];


// definition of the whole scenario parameters
//
export type ScenarioParameters = {
    routingProtocol: "PRoPHET" | "Epidemic",
    heartbeatsDelay: number,
    maxPacketHops: number,
    packetBufferCap: number,
    maxRadioRange: number,
    packetDelayRange: {
        min: number,
        max: number
    }
}

// default params definition
//
export const DefaultScenarioParams: ScenarioParameters = {
    routingProtocol: ScenarioParamsConstants.PRoPHET,
    heartbeatsDelay: ScenarioParamsConstants.DEF_HEARTBEATS,
    maxPacketHops: ScenarioParamsConstants.MAX_HOPS,
    packetBufferCap: ScenarioParamsConstants.MAX_CAP,
    maxRadioRange: ScenarioParamsConstants.DEFAULT_RANGE,
    packetDelayRange: {
        min: ScenarioParamsConstants.MIN_DELAY,
        max: ScenarioParamsConstants.MAX_DELAY
    }
}
