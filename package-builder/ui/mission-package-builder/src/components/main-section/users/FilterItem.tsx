import '../../../styles/main-section/users-section/filter.css';

export interface FilterItemProps {
    label: string,
    active: boolean,
    clickHandler: () => void
}

export default function FilterItem({ label, active, clickHandler }: FilterItemProps) {
    return (
        <li>
            <button className={`filter-item ${active ? 'active' : ''}`}
                onClick={clickHandler}>
                {label}
            </button>
        </li>
    );
}