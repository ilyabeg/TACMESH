import UsersSection from "./users/UsersSection";
import '../../styles/main-section/mainBody.css';

export default function MainBody() {
    return (
        <div className="main-body-container">

            {/* --- MISSION ID --- */}

            <div className="body-title-container">
                <h2 className="body-title">Mission Identifier</h2>
            </div>

            <div className="mission-id-container">

            </div>

            {/* --- USERS & PERMISSIONS --- */}
            <UsersSection />

        </div>
    );
}