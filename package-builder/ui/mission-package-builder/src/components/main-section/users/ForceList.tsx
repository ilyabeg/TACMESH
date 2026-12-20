import { UserRole, MaxUserIdLength, type ForceUser } from '../../../../types/ForceUser';
import '../../../styles/main-section/users-section/forceList.css';
import { FilterOption } from './Filter';
import { useMissionPkgContext } from '../../../App';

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

    const { pkg, updatePkg } = useMissionPkgContext(); // use mission package context
    const users: ForceUser[] = pkg.users;

    // remove user click handler
    //
    const onRemoveClick = (userId: string) => updatePkg('users', users.filter(user => user.id !== userId));

    // id validation
    //
    const validateId = (oldId: string, newId: string) => {
        if (newId.trim() === '' || newId.length > MaxUserIdLength) return;

        // set id and update users
        updatePkg('users', users.map(user => user.id === oldId ? { ...user, id: newId } : user));
    }

    // role selection
    //
    const userRoleSelected = (userId: string, role: UserRole) => {
        // set role and update users
        updatePkg('users', users.map(u => u.id === userId ? { ...u, role: role } : u));
    }

    // key issuance click
    //
    const issueKey = (userId: string) => {
        if (userId.trim() === '') return;

        // To DO... 
    }

    return (
        <div className="force-list-container">
            <table className='force-table'>

                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Role</th>
                        <th>Public Keys</th>
                        <th>Status</th>
                        <th>User Removal</th>
                    </tr>
                </thead>

                <tbody>
                    {users
                        .filter((user) => filter === FilterOption.All || FilterRoles[filter] === user.role)
                        .map((user) => (
                            <tr key={user.id}>

                                <td>
                                    <input
                                        type="text"
                                        defaultValue={user.id}
                                        className='user-id-input'
                                        onBlur={e => validateId(user.id, e.target.value)} />
                                </td>

                                <td>
                                    <select
                                        className={`user-role ${user.role.toLowerCase()}`}
                                        value={user.role}
                                        onChange={e => userRoleSelected(user.id, e.target.value as UserRole)}
                                    >
                                        {Object.values(UserRole).map(role => (
                                            <option key={role} value={role}>
                                                {role}
                                            </option>
                                        ))}
                                    </select>
                                </td>

                                {/* key issuance: display button if no keys */}
                                <td className='users-keys'>
                                    {(user.ecdsaKey.trim() === '' || user.ecdhKey.trim() === '')
                                        ?
                                        <button className='issue-keys-btn' onClick={() => issueKey(user.id)}>
                                            Issue Keys
                                        </button>
                                        :
                                        <span>ECDSA {user.ecdsaKey} / ECDH {user.ecdhKey}</span>
                                    }
                                </td>

                                <td>
                                    <span className={`user-status ${user.status.toLowerCase()}`}>
                                        {user.status}
                                    </span>
                                </td>

                                <td>
                                    <button
                                        className='remove-user-btn'
                                        onClick={() => onRemoveClick(user.id)}>
                                        Remove
                                    </button>
                                </td>

                            </tr>
                        ))}
                </tbody>

            </table>
        </div >
    );
}