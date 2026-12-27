import { validateAllUsers } from '../utils/UserValidation';
import type { ForceUser } from './ForceUser';
import { DefaultScenarioParams, type ScenarioParameters } from './ScenarioParameters';

// point on map definition
//
export type Point = {
    x: number,
    y: number
}

// definition of the entire mission package type
//
export type MissionPackage = {
    missionId: string,
    version: number,
    publicKey: string,
    users: ForceUser[],
    demFile: string | null,
    rescuePoint: Point | null,
    signature: string,
    hostilePoints: Point[] | null,
    hostilesViewshed: string | null,
    scenarioParams: ScenarioParameters | null
}

// a default package constant for temporary use
//
export const DefaultPackage: MissionPackage = {
    missionId: '',
    version: -1,
    publicKey: '',
    users: [],
    demFile: null,
    rescuePoint: null,
    signature: '',
    hostilePoints: [],
    hostilesViewshed: null,
    scenarioParams: DefaultScenarioParams
}

// function to validate all mission package fields
//
export function validateMissionPkg(pkg: MissionPackage): boolean {
    const validId = pkg.missionId.trim() !== '';
    const validVersion = pkg.version !== -1;
    const validUsers = validateAllUsers(pkg.users);
    const validDem = pkg.demFile !== null;
    const validRescue = pkg.rescuePoint !== null;
    return validId && validVersion && validUsers && validDem && validRescue;
}