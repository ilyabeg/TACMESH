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
        { label: 'Mission Key Derived', done: pkg?.publicKey.length ? pkg?.publicKey.length > 0 : false },
        { label: 'Users, Roles & Keys', done: validateAllUsers(users) },
        { label: 'Terrain DEM Loaded', done: Boolean(pkg?.demFile) },
        { label: 'Rescue Point Set', done: Boolean(pkg?.rescuePoint) }
    ];

    const done = checklistItems.filter(item => item.done === true).length;

    // check if ready to get mission key before click
    //
    const canDeriveKey = (): boolean => {
        const validId = pkg.missionId.trim() !== '';
        const validUsers = validateAllUsers(users);
        const validDem = pkg.demFile !== null;
        const validRescue = pkg.rescuePoint != null;
        return validId && validUsers && validDem && validRescue;
    }

    return (
        <div className='checklist-container'>

            <div className='checklist-title-container'>
                <span className='checklist-title'>Mandatory Checklist</span>
                <span className='checklist-count'>{done}/5 complete</span>
            </div>

            <ol className='checklist'>
                {checklistItems.map(item => (
                    <ChecklistItem key={item.label} label={item.label} done={item.done} />
                ))}
            </ol>

            <div className='btn-container checklist' style={{ 'width': 'fit-content' }}>
                <button className={`derive-key-btn ${!canDeriveKey() ? 'locked' : ''}`}>
                    Derive Public Mission Key
                </button>
            </div>

        </div>
    );
}