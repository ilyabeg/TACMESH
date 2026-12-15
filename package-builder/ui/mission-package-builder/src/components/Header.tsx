import '../styles/header.css';
import { SquareArrowUpRightExit } from 'lucide-react';
import { PackageOpen } from 'lucide-react';

export default function Header() {
    return (
        <>
            <div className="header-container">

                <div className='header-title-container'>
                    <div className='title-icon-container'>
                        <PackageOpen className='icon mission-package-icon' />
                    </div>

                    <h2 className="title">TACMESH Mission Package Builder</h2>
                </div>

                <div className='btn-container'>
                    <button className="export-btn">
                        <SquareArrowUpRightExit className="icon" style={{ 'height': '18px', 'width': '18px' }} />
                        Sign & Export
                    </button>
                </div>

            </div>
        </>
    )
}