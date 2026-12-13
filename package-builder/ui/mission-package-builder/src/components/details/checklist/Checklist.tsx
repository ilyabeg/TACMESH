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
                <ChecklistItem label='Mission Identifier' />
                <ChecklistItem label='Mission Key Derived' />
                <ChecklistItem label='Users & Private Keys' />
                <ChecklistItem label='Terrain DEM Loaded' />
                <ChecklistItem label='Rescue Point Set' />
            </ol>

        </div>
    );
}