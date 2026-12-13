import '../../styles/details/detailItem.css';

export interface DetailItemProps {
    label: string,
    value: string
}

export default function DetailItem({ label, value }: DetailItemProps) {
    return (
        <li>
            <div className='detail-container'>
                <span className='detail-label'>{label}</span>
                <span className='detail-value'>{value}</span>
            </div>
        </li>
    );
}