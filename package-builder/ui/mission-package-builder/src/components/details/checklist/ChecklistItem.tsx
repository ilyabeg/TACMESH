import '../../../styles/details/checklistItem.css';
import { CircleCheck } from 'lucide-react';
import { CircleX } from 'lucide-react';

export interface ChecklistItemProps {
    label: string,
    done: boolean
}

export default function ChecklistItem({ label, done }: ChecklistItemProps) {
    return (
        <li>
            <div className='checklist-item-container'>
                {done && <CircleCheck className="icon done-item" />}
                {!done && <CircleX className="icon missing-item" />}
                <span className="checklist-item">{label}</span>
            </div>
        </li >
    );
}