import '../../styles/fields/fields.css';
import { SquareCheckBig } from 'lucide-react';
import { UserRoundKey } from 'lucide-react';
import { FingerprintPattern } from 'lucide-react';
import { Map } from 'lucide-react';
import { Radar } from 'lucide-react';
import { MapPin } from 'lucide-react';
import { SlidersHorizontal } from 'lucide-react';
import FieldItem from './FieldItem';
import { validateMissionPkg } from '../../types/MissionPackage';
import { signAndExportPkg, useMissionPkgContext } from '../../App';

export default function PackageFields() {

    const { pkg, updatePkg } = useMissionPkgContext(); // access package context

    // determine if mission package is ready for signing & export
    const validPkg: boolean = validateMissionPkg(pkg);

    return (
        <div className='fields-sidebar'>
            <div className="fields-container">

                <span className="mandatory-title">MANDATORY</span>
                <ol className='fields-list'>
                    <div className='field-item-container'>
                        <FieldItem
                            label='Mission ID'
                            sectionId='mission-id-sec'
                            icon={<FingerprintPattern className="icon" />} />
                    </div>

                    <div className='field-item-container'>
                        <FieldItem
                            label='Users & Permissions'
                            sectionId='users-sec'
                            icon={<UserRoundKey className="icon" />} />
                    </div>

                    <div className='field-item-container'>
                        <FieldItem
                            label='Digital Elevation Model'
                            sectionId='dem-window-sec'
                            icon={<Map className="icon" />} />
                    </div>

                    <div className={`field-item-container ${!pkg.demFile ? 'locked' : ''}`}>
                        <FieldItem
                            label='Rescue Point'
                            sectionId='dem-window-sec'
                            icon={<MapPin className="icon" />} />
                    </div>
                </ol>

                <span className="optional-title">OPTIONAL</span>
                <ol className='fields-list'>
                    <div className={`field-item-container ${!pkg.demFile ? 'locked' : ''}`}>
                        <FieldItem
                            label='Hostile Points & Viewshed'
                            sectionId='dem-window-sec'
                            icon={<Radar className="icon" />} />
                    </div>

                    <div className='field-item-container'>
                        <FieldItem
                            label='Scenario Parameters'
                            sectionId='scenario-params-sec'
                            icon={<SlidersHorizontal className="icon" />} />
                    </div>
                </ol>

                <span className="export-title">EXPORT</span>
                <div className='field-item-container'>
                    <button
                        style={{ 'width': '100%' }}
                        className={`${!validPkg ? 'locked' : ''}`}
                        onClick={() => {
                            if (!validPkg) return;
                            signAndExportPkg(pkg, updatePkg);
                        }}
                    >
                        <SquareCheckBig className='icon' />
                        Sign & Export
                    </button>
                </div>

            </div>
            <div className='footer-container'>
                <span className='footer-text'>
                    Mission Package Builder v{pkg.version ? pkg.version.toFixed(1) : ''}
                </span>
            </div>
        </div>
    )
}