import FilterItem from "./FilterItem";
import '../../../styles/main-section/users-section/filter.css';

export default function Filter() {
    return (
        <ol className="filter-list">
            <FilterItem label="All" active={true} />
            <FilterItem label="Soldiers" active={false} />
            <FilterItem label="Medics" active={false} />
            <FilterItem label="Commanders" active={false} />
        </ol>
    );
}