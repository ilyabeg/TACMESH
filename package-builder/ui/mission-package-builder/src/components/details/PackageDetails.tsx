import '../../styles/details/details.css';
import DetailItem from './DetailItem';

export default function PackageDetails() {
    return (
        <div className="details-sidebar">

            <div className='title-container'>
                <span className='details-title'>Package Details</span>
                <span className='version-box'>DRAFT v1.0</span>
            </div>

            <div className="details-container">
                <ol className="details-list">
                    <DetailItem label='Mission ID' value='temp text' />
                    <DetailItem label='Version' value='temp text' />
                    <DetailItem label='Public Key' value='temp text' />
                    <DetailItem label='DEM' value='temp text' />
                    <DetailItem label='Rescue Point' value='temp text' />
                    <DetailItem label='Hostiles' value='temp text' />
                </ol>
            </div>

            <span className='details-msg'>Message</span>

        </div>
    );
}