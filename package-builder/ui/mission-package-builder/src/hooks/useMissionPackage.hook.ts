import { useState } from "react";
import { type MissionPackage, DefaultPackage } from "../../types/MissionPackage";
import { DefaultScenarioParams, type ScenarioParameters } from "../../types/ScenarioParameters";

// return type definition
//
export interface useMissionPkg {
    pkg: MissionPackage,
    updatePkg: <k extends keyof MissionPackage>(key: k, newValue: MissionPackage[k]) => void,
    updateScenarioParams: <k extends keyof ScenarioParameters>(key: k, newVal: ScenarioParameters[k]) => void
}

// custom hook to use the mission package state anywhere
// in the ptoject and update it
//
export default function useMissionPackage(): useMissionPkg {

    // mission package state
    //
    const [missionPackage, setMissionPackage] = useState<MissionPackage>(DefaultPackage);

    // helper to update the mission package through the child components: updates a specific
    // mission package field value via the provided key
    //
    function updatePackage<k extends keyof MissionPackage>(key: k, newValue: MissionPackage[k]) {
        setMissionPackage(previousFileds => ({ ...previousFileds, [key]: newValue }));
    }

    // scenario parameters updater function: updates a specific
    // scenario parameters field value via the provided key
    //
    function updateScenarioParams<k extends keyof ScenarioParameters>(key: k, newVal: ScenarioParameters[k]): void {
        setMissionPackage(previousFileds =>
        ({
            ...previousFileds,
            scenarioParams: {
                ...previousFileds.scenarioParams ?? DefaultScenarioParams,
                [key]: newVal
            }
        }));
    }

    // return all for use
    return { pkg: missionPackage, updatePkg: updatePackage, updateScenarioParams };
}