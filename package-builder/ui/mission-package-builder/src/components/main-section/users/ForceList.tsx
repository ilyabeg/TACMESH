import { MaxUserIdLength, UserRole, UserStatus, type ForceUser } from '../../../types/ForceUser';
import '../../../styles/main-section/users-section/forceList.css';
import { FilterOption } from './Filter';
import { useMissionPkgContext } from '../../../App';
import { validUserId } from '../../../utils/UserValidation';
import { sendMessage } from '../../../ipc/ipcHandler';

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

    // id validation
    //
    const validateId = (oldId: string, newId: string, userIndex: number) => {
        if (!validUserId(users, newId, userIndex)) return false;

        // set id and update users
        updatePkg('users', users.map(user => user.id === oldId ? { ...user, id: newId } : user));
        return true;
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

        // request the user keys from the backend
        //
        async function getUserKeys() {
            const response = await sendMessage("issueUserKeys", { "userId": userId });
            if (response) {

                // get response data
                //
                const resId = response["userId"];
                const resEcdh = response["ecdhPublicKey"];
                const resEcdsa = response["ecdsaPublicKey"];

                // find the user inside the users list 
                // and update his keys and status
                //
                updatePkg("users", users.map(user => (
                    user.id === resId
                        ? { ...user, ecdhKey: resEcdh, ecdsaKey: resEcdsa, status: UserStatus.ISSUED }
                        : user
                )));
            }
        }
        getUserKeys(); // execute the request function
    }

    // remove user click handler
    //
    const onRemoveClick = (userId: string) => updatePkg('users', users.filter(user => user.id !== userId));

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
                    {users.map((user, index) => {
                        if (filter !== FilterOption.All && FilterRoles[filter] !== user.role) return null;

                        return (
                            <tr key={user.id}>

                                <td>
                                    <input
                                        type="text"
                                        defaultValue={user.id}
                                        className='user-id-input'
                                        maxLength={MaxUserIdLength}
                                        disabled={user.status === UserStatus.ISSUED}
                                        onBlur={e => {
                                            if (!validateId(user.id, e.target.value, index)) {
                                                e.target.value = user.id; // snap back to last valid value
                                                return;
                                            }
                                        }} />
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
                                        <button
                                            className={`issue-keys-btn ${user.status === UserStatus.ISSUED ? 'disabled' : ''}`}
                                            disabled={user.status === UserStatus.ISSUED}
                                            onClick={() => issueKey(user.id)}>
                                            Issue Keys
                                        </button>
                                        :
                                        <span>ECDSA ...{user.ecdsaKey.slice(-8, -2)} / ECDH ...{user.ecdhKey.slice(-8, -2)}</span>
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
                        );
                    })}
                </tbody>

            </table>
        </div >
    );
}