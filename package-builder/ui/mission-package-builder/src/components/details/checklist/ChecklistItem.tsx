import '../../../styles/details/checklistItem.css';

export interface ChecklistItemProps {
    label: string,
}

export default function ChecklistItem({ label }: ChecklistItemProps) {
    return (
        <li>
            <span className="checklist-item">{label}</span>
        </li>
    );
}