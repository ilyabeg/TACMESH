import '../../../styles/main-section/users-section/filter.css';

export interface FilterItemProps {
    label: string,
    active: boolean
}

export default function FilterItem({ label, active }: FilterItemProps) {
    return (
        <li>
            <button className={`filter-item ${active ? 'active' : ''}}`}>
                {label}
            </button>
        </li>
    );
}