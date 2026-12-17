import { useContext, useEffect, useState } from 'react';
import { UserRole, UserStatus, type ForceUser } from '../../../../types/ForceUser';
import '../../../styles/main-section/users-section/forceList.css';
import { FilterOption } from './Filter';
import { MissionPkgContext } from '../../../App';

// roles by the filter record definitions to 
// filter out the unselected roles
//
const FilterRoles: Record<FilterOption, UserRole | null> = {
    [FilterOption.All]: null,
    [FilterOption.Soldiers]: UserRole.SOLDIER,
    [FilterOption.Medics]: UserRole.MEDIC,
    [FilterOption.Commanders]: UserRole.COMMANDER
}

export interface ForceListProps {
    filter: FilterOption
}

export default function ForceList({ filter }: ForceListProps) {

    const pkgContext = useContext(MissionPkgContext); // use mission package context

    // temporary users design for testing
    //
    const createTempUsers = (): ForceUser[] => {
        const user1: ForceUser = {
            id: 'Node-01',
            role: UserRole.SOLDIER,
            ecdhKey: 'p1k2v5n2c3m8',
            ecdsaKey: 'p1k2v5n2c3m8',
            status: UserStatus.ISSUED
        }
        const user2: ForceUser = {
            id: 'Node-02',
            role: UserRole.MEDIC,
            ecdhKey: 'p1k2v5n2c3m8',
            ecdsaKey: 'p1k2v5n2c3m8',
            status: UserStatus.ISSUED
        }
        const user3: ForceUser = {
            id: 'Node-03',
            role: UserRole.COMMANDER,
            ecdhKey: 'p1k2v5n2c3m8',
            ecdsaKey: 'p1k2v5n2c3m8',
            status: UserStatus.UNISSUED
        }
        return [user1, user2, user3];
    }

    // add the new users on first render
    //
    useEffect(() => {
        pkgContext?.updatePkg('users', createTempUsers());
    }, []);

    return (
        <div className="force-list-container">
            <table className='force-table'>

                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Role</th>
                        <th>Public Keys</th>
                        <th>Status</th>
                    </tr>
                </thead>

                <tbody>
                    {pkgContext?.pkg.users
                        .filter((user) => filter === FilterOption.All || FilterRoles[filter] === user.role)
                        .map((user) => (
                            <tr key={user.id}>

                                <td>
                                    {user.id}
                                </td>

                                <td>
                                    <span className={`user-role ${user.role.toLowerCase()}`}>
                                        {user.role}
                                    </span>
                                </td>

                                <td className='users-keys'>
                                    ECDSA {user.ecdsaKey} / ECDH {user.ecdhKey}
                                </td>

                                <td>
                                    <span className={`user-status ${user.status.toLowerCase()}`}>
                                        {user.status}
                                    </span>
                                </td>

                            </tr>
                        ))}
                </tbody>

            </table>
        </div >
    );
}