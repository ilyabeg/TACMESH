import Filter, { FilterOption } from "./Filter";
import '../../../styles/main-section/users-section/usersSection.css';
import ForceList from "./ForceList";
import { useState } from "react";
import { Plus, Info } from 'lucide-react';
import { UserRole, DefaultUser, type ForceUser } from "../../../types/ForceUser";
import { useMissionPkgContext } from "../../../App";
import { isUserComplete } from "../../../utils/UserValidation";

export default function UsersSection() {

    const { pkg, updatePkg } = useMissionPkgContext(); // access mission package context
    const users: ForceUser[] = pkg.users;

    // selected filter state
    const [selectedFilter, setFilter] = useState<FilterOption>(FilterOption.All);

    // total commanders and medics in the force
    const commanders = users.filter(u => u.role === UserRole.COMMANDER).length;
    const medics = users.filter(u => u.role === UserRole.MEDIC).length;

    // check if all users are complete before adding new
    const allComplete = users.every((user, index) => isUserComplete(users, user, index));

    return (
        <div className="users-section-container">

            <div className="body-title-container">
                <h2 className="body-title">Users, Permissions & Key Issuance</h2>

                <div className='btn-container'>
                    <button
                        className={`add-user-btn ${!allComplete ? 'locked' : ''}`}
                        onClick={() => {
                            if (!allComplete) return;
                            setFilter(FilterOption.All);
                            updatePkg('users', [...users, { ...DefaultUser }]) // adds new object reference each time
                        }}>
                        <Plus className="icon" />
                        Add New User
                    </button>
                </div>
            </div>

            <div className="users-permissions-container">
                <Filter selectedFilter={selectedFilter} onSelect={setFilter} />
                <ForceList filter={selectedFilter} />
            </div>

            {(commanders === 0 || medics === 0) &&
                <div className='info-container' >
                    <Info className="icon info" />
                    <span className="info-msg">At least 1 Commander and Medic roles must be set.</span>
                </div>
            }

        </div>
    );
}