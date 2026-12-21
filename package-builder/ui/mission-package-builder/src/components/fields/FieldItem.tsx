import '../../styles/fields/fieldItem.css';
import type { ReactNode } from 'react';

export interface FieldItemProps {
    label: string,
    sectionId: string,
    icon: ReactNode
}

export default function FieldItem({ label, sectionId, icon }: FieldItemProps) {

    // scroll to main section handler by field item click
    //
    const scrollHandler = () => {
        document.getElementById(sectionId)?.scrollIntoView({
            behavior: 'smooth',
            block: 'start'
        });
    }

    return (
        <li style={{ 'width': '100%' }}>
            <button
                className='field-btn'
                onClick={scrollHandler}
            >
                {icon}
                {label}
            </button>
        </li>
    );
}