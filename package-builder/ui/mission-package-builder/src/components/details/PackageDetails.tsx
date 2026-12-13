import '../../styles/details/details.css';
import Checklist from './checklist/Checklist';
import DetailItem from './DetailItem';

export default function PackageDetails() {
    return (
        <div className="details-sidebar">

            <div className='title-container'>
                <span className='details-title'>Package Details</span>
                <span className='version-box'>DRAFT v1.0</span>
            </div>

            <div className='details-body-container'>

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

                <div className='details-bottom-container'>
                    <Checklist done={0} />
                    <span className='details-msg'>Message</span>
                </div>

            </div>

        </div>
    );
}