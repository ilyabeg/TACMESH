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
    publicKey: Uint8Array, // unsingned byte array = byte[]
    users: ForceUser[],
    demFile: File | null,
    rescuePoint: Point | null,
    signature: Uint8Array,
    hostilePoints: Point[] | null,
    hostilesViewshed: Uint8Array | null,
    scenarioParams: ScenarioParameters | null
}

// a default package constant for temporary use
//
export const DefaultPackage: MissionPackage = {
    missionId: '',
    version: -1,
    publicKey: new Uint8Array(),
    users: [],
    demFile: null,
    rescuePoint: null,
    signature: new Uint8Array(),
    hostilePoints: [],
    hostilesViewshed: null,
    scenarioParams: DefaultScenarioParams
}

// function to validate all mission package fields
//
export function validateMissionPkg(pkg: MissionPackage): boolean {
    const validId = pkg.missionId.trim() !== '';
    const validVersion = pkg.version === -1; // TEMP! untill pulled from backend
    const validKey = pkg.publicKey.length > 0;
    const validUsers = validateAllUsers(pkg.users);
    const validDem = pkg.demFile !== null;
    const validRescue = pkg.rescuePoint !== null;
    return validId && validVersion && validKey && validUsers && validDem && validRescue;
}