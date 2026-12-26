import '../styles/header.css';
import { SquareArrowUpRightExit } from 'lucide-react';
import { PackageOpen } from 'lucide-react';
import { validateMissionPkg } from '../types/MissionPackage';
import { signAndExportPkg, useMissionPkgContext } from '../App';

export default function Header() {

    const { pkg, updatePkg } = useMissionPkgContext(); // access pkg context

    // determine if mission package is ready for signing & export
    const validPkg: boolean = validateMissionPkg(pkg);

    return (
        <>
            <div className="header-container">

                <div className='header-title-container'>
                    <div className='title-icon-container'>
                        <PackageOpen className='icon mission-package-icon' />
                    </div>

                    <h2 className="title">TACMESH Mission Package Builder</h2>
                </div>

                <div className='btn-container'>
                    <button
                        className={`${!validPkg ? 'locked' : ''}`}
                        onClick={() => {
                            if (!validPkg) return;
                            signAndExportPkg(pkg, updatePkg);
                        }}
                    >
                        <SquareArrowUpRightExit className="icon" style={{ 'height': '18px', 'width': '18px' }} />
                        Sign & Export
                    </button>
                </div>

            </div>
        </>
    )
}