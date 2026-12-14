import FilterItem from "./FilterItem";
import '../../../styles/main-section/users-section/filter.css';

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
    return (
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
    );
}