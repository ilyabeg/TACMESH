import { useContext } from 'react';
import '../../../styles/details/checklist.css';
import ChecklistItem from './ChecklistItem';
import { MissionPkgContext } from '../../../App';
import type { MissionPackage } from '../../../../types/MissionPackage';

export default function Checklist() {

    const pkgContext = useContext(MissionPkgContext); // use the package context
    const pkg: MissionPackage | undefined = pkgContext?.pkg;

    // mapped items
    //
    const checklistItems = [
        { label: 'Mission Identifier Set', done: Boolean(pkg?.missionId.trim()) },
        { label: 'Mission Key Derived', done: pkg?.publicKey.length ? pkg?.publicKey.length > 0 : false },
        { label: 'Users, Roles & Keys', done: pkg?.users ? pkg?.users.length > 0 : false },
        { label: 'Terrain DEM Loaded', done: Boolean(pkg?.demFile) },
        { label: 'Rescue Point Set', done: Boolean(pkg?.rescuePoint) }
    ];

    const done = checklistItems.filter(item => item.done === true).length;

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

        </div>
    );
}