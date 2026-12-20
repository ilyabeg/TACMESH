import Filter, { FilterOption } from "./Filter";
import '../../../styles/main-section/users-section/usersSection.css';
import ForceList from "./ForceList";
import { useState } from "react";
import { Plus, Info } from 'lucide-react';
import { UserRole } from "../../../../types/ForceUser";
import { useMissionPkgContext } from "../../../App";
import { DefaultUser } from '../../../../types/ForceUser';

export default function UsersSection() {

    const { pkg, updatePkg } = useMissionPkgContext(); // access mission package context

    // selected filter state
    const [selectedFilter, setFilter] = useState<FilterOption>(FilterOption.All);

    // total commanders in the force
    const totalCommanders = pkg.users.filter(u => u.role === UserRole.COMMANDER).length;

    return (
        <div className="users-section-container">

            <div className="body-title-container">
                <h2 className="body-title">Users, Permissions & Key Issuance</h2>

                <div className="btn-container">
                    <button
                        className="add-user-btn"
                        onClick={() => updatePkg('users', [...pkg.users, DefaultUser])}>
                        <Plus className="icon" />
                        Add New User
                    </button>
                </div>
            </div>

            <div className="users-permissions-container">
                <Filter selectedFilter={selectedFilter} onSelect={setFilter} />
                <ForceList filter={selectedFilter} />
            </div>

            {totalCommanders === 0 &&
                <div className="info-container">
                    <Info className="icon info" />
                    <span className="info-msg">At least 1 Commander and Medic roles must be set.</span>
                </div>
            }

        </div>
    );
}