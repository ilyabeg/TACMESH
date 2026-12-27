import '../../styles/details/details.css';
import Checklist from './checklist/Checklist';
import DetailItem from './DetailItem';
import { useMissionPkgContext } from '../../App.tsx';

export default function PackageDetails() {

    const { pkg } = useMissionPkgContext(); // access package context

    // pull the Digital Elevation Model file 
    // name from the file path string
    //
    const demFileName = pkg.demFile?.replaceAll('\\', '/').split('/').pop();

    const missing: string = "Missing"; // missing string to indicate missing detail

    // mapped items
    //
    const detailsItems = [
        { label: 'Mission ID', value: pkg.missionId ? (pkg.missionId.length > 0 ? pkg.missionId : missing) : missing },
        { label: 'Version', value: pkg.version ? pkg.version.toFixed(1) : missing },
        { label: 'DEM', value: demFileName ? demFileName : missing },
        { label: 'Rescue Point', value: pkg.rescuePoint ? `${pkg.rescuePoint.x.toFixed(5)},${pkg.rescuePoint.y.toFixed(5)}` : missing },
        { label: 'Hostiles', value: pkg.hostilePoints ? `${pkg.hostilePoints.length} mapped` : missing }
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