import '../../../styles/details/checklist.css';
import ChecklistItem from './ChecklistItem';

export interface ChecklistProps {
    done: number
}

export default function Checklist({ done }: ChecklistProps) {
    return (
        <div className='checklist-container'>

            <div className='checklist-title-container'>
                <span className='checklist-title'>Mandatory Checklist</span>
                <span className='checklist-count'>{done}/5 complete</span>
            </div>

            <ol className='checklist'>
                <ChecklistItem label='Mission Identifier Set' done={true} />
                <ChecklistItem label='Mission Key Derived' done={true} />
                <ChecklistItem label='Users, Roles & Keys' done={false} />
                <ChecklistItem label='Terrain DEM Loaded' done={false} />
                <ChecklistItem label='Rescue Point Set' done={false} />
            </ol>

        </div>
    );
}