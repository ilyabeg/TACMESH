import Filter, { FilterOption } from "./Filter";
import '../../../styles/main-section/users-section/usersSection.css';
import ForceList from "./ForceList";
import { useContext, useState } from "react";
import { Plus } from 'lucide-react';
import { Info } from 'lucide-react';
import { UserRole } from "../../../../types/ForceUser";
import { MissionPkgContext } from "../../../App";

export default function UsersSection() {

    const pkgContext = useContext(MissionPkgContext); // use mission package context

    // selected filter state
    const [selectedFilter, setFilter] = useState<FilterOption>(FilterOption.All);

    // total commanders in the force
    //
    const totalCommander = pkgContext?.pkg.users.filter(u => u.role === UserRole.COMMANDER).length;

    return (
        <div className="users-section-container">

            <div className="body-title-container">
                <h2 className="body-title">Users, Permissions & Key Issuance</h2>

                <div className="btn-container">
                    <button className="add-user-btn">
                        <Plus className="icon" />
                        Add New User
                    </button>
                </div>
            </div>

            <div className="users-permissions-container">
                <Filter selectedFilter={selectedFilter} onSelect={setFilter} />
                <ForceList filter={selectedFilter} />
            </div>

            {totalCommander && !(totalCommander > 0) &&
                <div className="info-container">
                    <Info className="icon info" />
                    <span className="info-msg">At least 1 Commander role must be set.</span>
                </div>
            }

        </div>
    );
}