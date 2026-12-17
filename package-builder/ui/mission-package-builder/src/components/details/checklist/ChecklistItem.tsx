import '../../../styles/details/checklistItem.css';
import { Check } from 'lucide-react';
import { X } from 'lucide-react';

export interface ChecklistItemProps {
    label: string,
    done: boolean
}

export default function ChecklistItem({ label, done }: ChecklistItemProps) {
    return (
        <li>
            <div className='checklist-item-container'>
                {done && <Check className="icon done-item" />}
                {!done && <X className="icon missing-item" />}
                <span className="checklist-item">{label}</span>
            </div>
        </li >
    );
}