import FilterItem from "./FilterItem";
import '../../../styles/main-section/users-section/filter.css';
import { useMissionPkgContext } from "../../../App";

// constant filter options strings
//
export const FilterOption = {
    All: 'All',
    Soldiers: 'Soldiers',
    Medics: 'Medics',
    Commanders: 'Commanders'
}
export type FilterOption = (typeof FilterOption)[keyof typeof FilterOption];

export interface FilterProps {
    selectedFilter: FilterOption,
    onSelect: (oprions: FilterOption) => void
}

export default function Filter({ selectedFilter, onSelect }: FilterProps) {

    const { pkg } = useMissionPkgContext(); // access mission package context

    return (
        <div className="filter-list-container">
            <ol className="filter-list">
                {/* map the filter options to filter items */}
                {Object.values(FilterOption).map((filterOption) => (
                    <FilterItem
                        key={filterOption}
                        label={filterOption}
                        active={selectedFilter === filterOption}
                        clickHandler={() => onSelect(filterOption)}
                    />
                ))}
            </ol>
            <span className="total-users">Total {pkg.users.length}</span>
        </div>
    );
}