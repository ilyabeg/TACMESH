import '../../styles/fields/fields.css';
import FieldItem from './FieldItem';

export default function PackageFields() {
    return (
        <div className='fields-sidebar'>
            <div className="fields-container">

                <span className="mandatory-title">MANDATORY</span>
                <ol className='fields-list'>
                    <FieldItem label='Mission ID' />
                    <FieldItem label='Users & Permissions' />
                    <FieldItem label='Digital Elevation Model' />
                    <FieldItem label='Rescue Point' />
                </ol>

                <span className="optional-title">OPTIONAL</span>
                <ol className='fields-list'>
                    <FieldItem label='Hostile Points & Viewshed' />
                    <FieldItem label='Scenario Parameters' />
                </ol>

                <span className="export-title">EXPORT</span>
                <button className='export-btn-fields'>Sign & Export</button>

            </div>
            <div className='footer-container'>
                <span className='footer-text'>
                    Mission Package Builder v1.0
                </span>
            </div>
        </div>
    )
}