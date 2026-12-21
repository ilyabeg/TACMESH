
// max user id length
//
export const MaxUserIdLength = 16;

// users roles string constants
//
export const UserRole = {
    SOLDIER: 'SOLDIER',
    MEDIC: 'MEDIC',
    COMMANDER: 'COMMANDER'
}
export type UserRole = (typeof UserRole)[keyof typeof UserRole];

// users public keys issuance status string constants
//
export const UserStatus = {
    ISSUED: 'ISSUED',
    UNISSUED: 'UNISSUED'
}
export type UserStatus = (typeof UserStatus)[keyof typeof UserStatus];

// force user definition
//
export type ForceUser = {
    id: string,
    role: UserRole,
    ecdsaKey: string,
    ecdhKey: string,
    status: UserStatus
}

// default user constant
//
export const DefaultUser: ForceUser = {
    id: '',
    role: UserRole.SOLDIER,
    ecdsaKey: '',
    ecdhKey: '',
    status: UserStatus.UNISSUED
}