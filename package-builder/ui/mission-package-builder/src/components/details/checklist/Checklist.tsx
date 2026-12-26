import '../../../styles/details/checklist.css';
import ChecklistItem from './ChecklistItem';
import { useMissionPkgContext } from '../../../App';
import type { ForceUser } from '../../../types/ForceUser';
import { validateAllUsers } from '../../../utils/UserValidation';

export default function Checklist() {

    const { pkg } = useMissionPkgContext(); // access package context
    const users: ForceUser[] = pkg.users;

    // mapped items
    //
    const checklistItems = [
        { label: 'Mission Identifier Set', done: Boolean(pkg?.missionId.trim()) },
        { label: 'Users, Roles & Keys', done: validateAllUsers(users) },
        { label: 'Terrain DEM Loaded', done: Boolean(pkg?.demFile) },
        { label: 'Rescue Point Set', done: Boolean(pkg?.rescuePoint) }
    ];

    const done = checklistItems.filter(item => item.done === true).length;

    return (
        <div className='checklist-container'>

            <div className='checklist-title-container'>
                <span className='checklist-title'>Mandatory Checklist</span>
                <span className={`checklist-count ${done === 4 ? 'done' : ''}`}>{done}/4 complete</span>
            </div>

            <ol className='checklist'>
                {checklistItems.map(item => (
                    <ChecklistItem key={item.label} label={item.label} done={item.done} />
                ))}
            </ol>

        </div>
    );
}