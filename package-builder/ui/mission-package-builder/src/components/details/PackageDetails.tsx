import { useContext } from 'react';
import '../../styles/details/details.css';
import Checklist from './checklist/Checklist';
import DetailItem from './DetailItem';
import { MissionPkgContext } from '../../App.tsx';
import type { MissionPackage } from '../../../types/MissionPackage.ts';

export default function PackageDetails() {

    const pkgContext = useContext(MissionPkgContext); // use the package context
    const pkg: MissionPackage | undefined = pkgContext?.pkg;

    // missing string to indicate missing detail
    //
    const missing: string = "Missing";

    // mapped items
    //
    const detailsItems = [
        { label: 'Mission ID', value: pkg?.missionId ? (pkg?.missionId.length > 0 ? pkg?.missionId : missing) : missing },
        { label: 'Version', value: pkg?.version ? pkg?.version.toFixed(1) : missing },
        { label: 'Mission Key', value: pkg?.publicKey ? (pkg?.publicKey.length > 0 ? pkg?.publicKey.toString() : missing) : missing },
        { label: 'DEM', value: pkg?.demFile ? pkg?.demFile.name : missing },
        { label: 'Rescue Point', value: pkg?.rescuePoint ? `${pkg?.rescuePoint.x.toFixed(5)},${pkg?.rescuePoint.y.toFixed(5)}` : missing },
        { label: 'Hostiles', value: pkg?.hostilePoints ? `${pkg?.hostilePoints.length} mapped` : missing }
    ];

    return (
        <div className="details-sidebar">

            <div className='title-container'>
                <span className='details-title'>Package Details</span>
                <span className='version-box'>DRAFT</span>
            </div>

            <div className='details-body-container'>

                <div className="details-container">
                    <ol className="details-list">
                        {detailsItems.map(item => (
                            <DetailItem label={item.label} value={item.value} />
                        ))}
                    </ol>
                </div>

                <div className='details-bottom-container'>
                    <Checklist />
                </div>

            </div>

        </div>
    );
}