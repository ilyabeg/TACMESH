import UsersSection from "./users/UsersSection";
import '../../styles/main-section/mainBody.css';
import DemWindow from "./dem/DemWindow";
import MissionId from "./MissionIdSection";
import ScenarioParameters from "./parameters/ScenarioParameters";

export default function MainBody() {
    return (
        <div className="main-body-container">

            {/* --- MISSION ID --- */}
            <div id="mission-id-sec">
                <MissionId />
            </div>

            {/* --- USERS & PERMISSIONS --- */}
            <div id="users-sec">
                <UsersSection />
            </div>

            {/* --- DEM TERRAIN WINDOW --- */}
            <div id="dem-window-sec">
                <DemWindow dem={null} />
            </div>

            {/* --- RESCUE POINT --- */}

            {/* HOSTILE POINTS & VIEWSHED */}

            {/* SCENARIO PARAMETERS */}
            <div id="scenario-params-sec">
                <ScenarioParameters />
            </div>

        </div>
    );
}