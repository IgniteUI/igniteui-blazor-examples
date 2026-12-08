import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';

// App.razor registers the icons of these templates in the "team-workload" collection.

// App.razor hands itself over, so that the Delete buttons can delete rows from its data.
window.treeGridWorkload = {
    initialize(app) {
        this.app = app;
    }
};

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

/** Deletes the row with the rows under it from the data of App.razor, which updates the totals above it. */
function deleteRow(row) {
    window.treeGridWorkload.app.invokeMethodAsync('DeleteRow', row.key);
}

// Pins Name only while the grid is at least 600 px wide: on a narrower grid, such as on a phone, the pinned column
// would leave no room to scroll the others into view. The first state is set as the column initializes, so that the
// grid renders it from the start. After that, the pin changes only when the width crosses 600 px, so a pin or unpin
// from the toolbar stays until then, and in the next frame, once the grid has taken its new width. It sets the
// column that columnInit gives, not the Pinned parameter: after the toolbar has changed the column, the igc-column
// element ignores pinned.
registerScript('WorkloadPinNameWhileWide', ({ detail: column, target: grid }) => {
    if (column.field !== 'Name') {
        return;
    }
    let wide = grid.offsetWidth >= 600;
    column.pinned = wide;
    new ResizeObserver(([entry]) => {
        const isWide = entry.contentRect.width >= 600;
        if (isWide !== wide) {
            wide = isWide;
            requestAnimationFrame(() => {
                column.pinned = isWide;
            });
        }
    }).observe(grid);
});

// Engineering (Backend and Frontend) and Design (Product Design) start expanded. The first team of
// every other department shows its members as soon as its department is expanded.
registerScript('WorkloadExpandRows', ({ target: grid }) => {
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
                ? html`<igc-avatar class="name__avatar" shape="rounded" src=${item.Photo} alt="" aria-hidden="true"></igc-avatar>`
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

// Screen readers read the projects as one line of text. The chips only show them: they are inert, and their labels
// are hidden as well, because Chrome still adds the text of an inert chip to the cell.
registerScript('WorkloadProjectsTemplate', ({ cell }) => html`
    <div class="projects">
        <span class="projects__text">${cell.value}</span>
        ${cell.value.split(', ').map((project) => html`<igc-chip class="project-chip" outlined inert><span aria-hidden="true">${project}</span></igc-chip>`)}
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
