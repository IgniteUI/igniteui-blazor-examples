import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';

// App.razor registers the icons of these templates in the "team-workload" collection.

/** "1 team", "3 teams". */
function formatCount(count, noun) {
    return `${count} ${noun}${count === 1 ? '' : 's'}`;
}

/** Sums up one of the members' own values. */
function sum(members, field) {
    return members.reduce((total, member) => total + (member[field] ?? 0), 0);
}

/**
 * Fills in what the grid shows but the data leaves out: the workload and status of every row, and the
 * allocated hours, capacity, tasks, performance and member count of each team and department, from the
 * members under it. Runs when the data loads and again after an edit or a delete.
 */
function updateTotals(items) {
    // Returns the members under a row, or the row itself when it is a member.
    const update = (item) => {
        const children = items.filter((child) => child.ParentID === item.ID);
        const members = item.Role ? [item] : children.flatMap(update);
        if (!item.Role) {
            item.Allocated = sum(members, 'Allocated');
            item.Capacity = sum(members, 'Capacity');
            item.Tasks = sum(members, 'Tasks');
            item.Performance = members.length ? Math.round((sum(members, 'Performance') / members.length) * 10) / 10 : 0;
            const memberCount = formatCount(members.length, 'member');
            item.Details = item.ParentID === -1 ? `${formatCount(children.length, 'team')} · ${memberCount}` : memberCount;
        }
        item.Workload = item.Capacity ? Math.round(((item.Allocated ?? 0) / item.Capacity) * 100) : 0;
        item.Status = item.Workload > 100 ? 'Overloaded' : item.Workload >= 85 ? 'At capacity' : 'Available';
        return members;
    };
    items.filter((item) => item.ParentID === -1).forEach(update);
    return items;
}

function formatHours(hours) {
    return `${hours} h`;
}

function formatPercent(percent) {
    return `${percent}%`;
}

function formatRating(rating) {
    return rating.toFixed(1);
}

function formatWeeklyHours(hours) {
    return hours.join(', ');
}

/** The five stars of a rating rounded to a half. */
function ratingStars(rating) {
    const halves = Math.round(rating * 2) / 2;
    return [1, 2, 3, 4, 5].map((star) => (halves >= star ? 'full' : halves >= star - 0.5 ? 'half' : 'empty'));
}

/** A bar's height in percent of the chart, which shows 0 to 150 % of the row's capacity. */
function barHeight(hours, capacity) {
    return capacity ? (Math.min(hours / capacity, 1.5) / 1.5) * 100 : 0;
}

function weeklyHoursLabel(hours) {
    return `Hours worked in the last 12 weeks: ${hours.join(', ')}`;
}

/** Clicks and Space/Enter stay with the buttons, so the grid does not also select the row or edit its active cell. */
function keepFromGrid(event) {
    if (!(event instanceof KeyboardEvent) || event.key === ' ' || event.key === 'Enter') {
        event.stopPropagation();
    }
}

/** Starts row editing in the first editable cell, the same as a double click on that cell. */
function editRow(row) {
    const grid = row.grid;
    const [column] = grid.visibleColumns
        .filter((c) => c.editable)
        .sort((a, b) => a.visibleIndex - b.visibleIndex);
    if (!column) {
        return;
    }
    // Activate the cell first, so that Tab, Enter and Escape work in the row as usual.
    grid.navigateTo(row.index, column.visibleIndex, ({ target }) => {
        target.activate();
        grid.getCellByKey(row.key, column.field).editMode = true;
    });
}

/** Recomputes the totals and binds the data again, so that sorting and filtering see the new values. */
function refreshTotals(grid) {
    grid.data = updateTotals([...grid.data]);
}

/** Deletes the row with the rows under it, and updates the totals above it. */
function deleteRow(row) {
    row.grid.deleteRow(row.key);
    refreshTotals(row.grid);
}

// The totals are filled in once the grid has the data of App.razor. Engineering (Backend and Frontend) and
// Design (Product Design) start expanded. The first team of every other department shows its members as
// soon as its department is expanded.
registerScript('WorkloadLoadTotals', ({ target: grid }) => {
    refreshTotals(grid);
    grid.expansionStates = new Map(
        ['Engineering', 'Backend', 'Frontend', 'Design', 'Product Design', 'Support', 'Growth', 'Enterprise',
            'Product Management', 'Accounting', 'Logistics', 'Talent', 'Compliance', 'IT Support']
            .map((name) => [grid.data.find((item) => item.Name === name).ID, true])
    );
});

// Departments and teams show totals, so their rows don't enter edit mode (double click, Enter or F2).
registerScript('WorkloadKeepTotalsReadOnly', ({ detail }) => {
    detail.cancel = !detail.rowData.Role;
});

registerScript('WorkloadRefreshTotals', ({ target: grid }) => refreshTotals(grid));

// The Actions column holds only buttons, so it is left out of the exported file.
registerScript('WorkloadExcludeActions', ({ detail }) => {
    const exporter = detail.exporter;
    const columns = exporter.columnExporting.subscribe((column) => {
        column.cancel = column.header === 'Actions';
    });
    const ended = exporter.exportEnded.subscribe(() => {
        columns.unsubscribe();
        ended.unsubscribe();
    });
});

registerScript('WorkloadFormatHours', (hours) => formatHours(hours));
registerScript('WorkloadFormatPercent', (percent) => formatPercent(percent));
registerScript('WorkloadFormatRating', (rating) => formatRating(rating));
registerScript('WorkloadFormatWeeklyHours', (hours) => formatWeeklyHours(hours));

registerScript('WorkloadNameTemplate', ({ cell }) => {
    const item = cell.row.data;
    return html`
        <div class="name">
            ${item.Photo
                ? html`<igc-avatar class="name__avatar" shape="rounded" src=${item.Photo} alt=""></igc-avatar>`
                : html`
                    <igc-avatar class="name__avatar name__avatar--group" shape="rounded" aria-hidden="true">
                        <igc-icon class="name__icon" name=${item.Icon} collection="team-workload"></igc-icon>
                    </igc-avatar>
                `}
            <div class="name__text">
                <span class="name__primary">${item.Name}</span>
                <span class="name__secondary">${item.Role ?? item.Details}</span>
            </div>
        </div>
    `;
});

registerScript('WorkloadStatusTemplate', ({ cell }) => html`
    <div class="status">
        <igc-badge class="status__dot" data-status=${cell.value} dot outlined aria-hidden="true"></igc-badge>
        <span class="status__text">${cell.value}</span>
    </div>
`);

registerScript('WorkloadProjectsTemplate', ({ cell }) => html`
    <div class="projects">
        ${cell.value.split(', ').map((project) => html`<igc-chip class="project-chip" outlined tabindex="-1">${project}</igc-chip>`)}
    </div>
`);

registerScript('WorkloadBarTemplate', ({ cell }) => html`
    <div class="workload">
        <igc-linear-progress class="workload__bar" value=${cell.value} hide-label animation-duration="0" aria-hidden="true"></igc-linear-progress>
        <span class="workload__value">${formatPercent(cell.value)}</span>
    </div>
`);

registerScript('WorkloadWeeklyHoursTemplate', ({ cell }) => {
    const hours = cell.value;
    const capacity = cell.row.data.Capacity;
    return html`
        <div class="weekly-hours" role="img" aria-label=${weeklyHoursLabel(hours)}>
            ${hours.map((week) => html`<span class="weekly-hours__bar" style=${`height: ${barHeight(week, capacity)}%`}></span>`)}
        </div>
    `;
});

registerScript('WorkloadPerformanceTemplate', ({ cell }) => html`
    <div class="rating" role="img" aria-label=${`Rated ${formatRating(cell.value)} out of 5`}>
        ${ratingStars(cell.value).map((star) => html`
            <span class="rating__star" data-star=${star}>
                <igc-icon class="rating__outline" name="star_border" collection="team-workload"></igc-icon>
                <igc-icon class="rating__fill" name="star" collection="team-workload"></igc-icon>
            </span>
        `)}
        <span class="rating__value" aria-hidden="true">${formatRating(cell.value)}</span>
    </div>
`);

registerScript('WorkloadLocationTemplate', ({ cell }) => html`
    <div class="location">
        <igc-icon class="location__icon" name="location_on" collection="team-workload" aria-hidden="true"></igc-icon>
        <span class="location__text">${cell.value}</span>
    </div>
`);

registerScript('WorkloadActionsTemplate', ({ cell }) => {
    const row = cell.row;
    const item = row.data;
    return html`
        <div class="actions" @click=${keepFromGrid} @keydown=${keepFromGrid}>
            <igc-icon-button
                variant="flat"
                name="edit"
                collection="team-workload"
                ?disabled=${!item.Role}
                aria-label=${`Edit ${item.Name}`}
                @click=${() => editRow(row)}>
            </igc-icon-button>
            <igc-icon-button
                variant="flat"
                name="delete"
                collection="team-workload"
                aria-label=${`Delete ${item.Name}`}
                @click=${() => deleteRow(row)}>
            </igc-icon-button>
        </div>
    `;
});
