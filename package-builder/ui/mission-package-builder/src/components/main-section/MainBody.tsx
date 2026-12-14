import UsersSection from "./users/UsersSection";
import '../../styles/main-section/mainBody.css';
import DemWindow from "./dem/DemWindow";
import MissionId from "./MissionIdSection";

export default function MainBody() {
    return (
        <div className="main-body-container">

            {/* --- MISSION ID --- */}
            <MissionId />

            {/* --- USERS & PERMISSIONS --- */}
            <UsersSection />

            {/* --- DEM TERRAIN WINDOW */}
            <DemWindow />

        </div>
    );
}