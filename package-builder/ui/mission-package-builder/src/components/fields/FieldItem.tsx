import '../../styles/fields/fieldItem.css';

export interface FieldItemProps {
    label: string,
}

export default function FieldItem({ label }: FieldItemProps) {
    return (
        <li>
            <button className='field-btn'>{label}</button>
        </li>
    );
}