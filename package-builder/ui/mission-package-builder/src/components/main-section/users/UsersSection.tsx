import Filter from "./Filter";
import '../../../styles/main-section/users-section/usersList.css';

export default function UsersSection() {
    return (
        <div className="users-section-container">

            <div className="body-title-container">
                <h2 className="body-title">Users, Permissions & Key Issuance</h2>
                <button className="add-user-btn">Add New User</button>
            </div>

            <div className="users-permissions-container">
                <Filter />
            </div>

        </div>
    );
}