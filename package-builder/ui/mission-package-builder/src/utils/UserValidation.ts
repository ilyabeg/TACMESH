import { MaxUserIdLength, UserRole, UserStatus, type ForceUser } from "../types/ForceUser";

// validates a specific user id
//
export function validUserId(
    allUsers: ForceUser[],
    userId: string,
    userIndex: number
): boolean {
    const id = userId.trim();
    if (id === '' || id.length > MaxUserIdLength) return false;

    // check user id duplication for all users 
    // except this one using his index
    //
    const duplicateUser = allUsers.some(
        (user, index) => index !== userIndex && user.id.trim().toLowerCase() === id.toLowerCase()
    );
    return !duplicateUser;
}

// checks user's keys
//
const validKeys = (user: ForceUser): boolean => {
    return user.ecdhKey.trim() !== '' &&
        user.ecdsaKey.trim() !== '' &&
        user.status === UserStatus.ISSUED;
}

// function to check if a user row is complete
//
export function isUserComplete(
    allUsers: ForceUser[],
    user: ForceUser,
    userIndex: number
): boolean {
    return validUserId(allUsers, user.id, userIndex) && validKeys(user);
}

// validates that ALL users are valid for the mission packet.
// no point re-checking username because user cannot be added
// without validating username first
//
export function validateAllUsers(allUsers: ForceUser[]): boolean {
    // commander count
    const commanders: number = allUsers.filter(user => user.role === UserRole.COMMANDER).length;

    // medic count
    const medics: number = allUsers.filter(user => user.role === UserRole.MEDIC).length;

    // all users have keys
    const validUsers: boolean = allUsers.every(user => validKeys(user));
    return commanders > 0 && medics > 0 && validUsers;
}