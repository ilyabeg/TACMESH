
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