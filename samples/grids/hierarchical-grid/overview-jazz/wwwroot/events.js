import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';

// App.razor registers the icons of these templates in the "material" collection.

const MONTHS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

/** The theme's colour variants of the style and award chips; Vocal Jazz and Nominated keep the default chip. */
const chipVariants = {
    'Afro Jazz': 'warning',
    'Cool Jazz': 'primary',
    'Latin Jazz': 'danger',
    'Jazz Fusion': 'success',
    'Grammy winner': 'warning'
};

/** The theme's colour variants of the status and song type dots. */
const dotVariants = {
    'On Tour': 'success',
    'In Studio': 'info',
    'On Break': 'warning',
    Vocal: 'success',
    Instrumental: 'info'
};

/** "Nov 5 – Dec 19, 2026"; the start takes its own year when the tour runs into the next one. */
function formatTourDates(start, end) {
    const day = (date) => `${MONTHS[date.getMonth()]} ${date.getDate()}`;
    const startYear = start.getFullYear() === end.getFullYear() ? '' : `, ${start.getFullYear()}`;
    return `${day(start)}${startYear} – ${day(end)}, ${end.getFullYear()}`;
}

/** "2.41M" from a million up, "984K" below. */
function formatListeners(listeners) {
    return listeners >= 1e6 ? `${(listeners / 1e6).toFixed(2)}M` : `${Math.round(listeners / 1e3)}K`;
}

/** "+6.3% this month", and a minus sign, not a hyphen, for a fall. */
function formatListenersChange(change) {
    return `${change < 0 ? '−' : '+'}${Math.abs(change).toFixed(1)}% this month`;
}

/** "18.4K" from a thousand up. */
function formatThousands(count) {
    return count >= 1e3 ? `${(count / 1e3).toFixed(1)}K` : `${count}`;
}

/** "1 win", "3 wins". */
function formatCount(count, noun) {
    return `${count} ${noun}${count === 1 ? '' : 's'}`;
}

function formatRating(rating) {
    return rating.toFixed(1);
}

/** The five star icons of a rating in halves. */
function ratingStars(rating) {
    return [1, 2, 3, 4, 5].map((star) => (rating >= star ? 'star' : rating >= star - 0.5 ? 'star_half' : 'star_border'));
}

/** "WK" for "Wanjiru Kamau". */
function initials(name) {
    return name.split(' ').map((part) => part[0]).join('');
}

/** Shows the root rows whose artist name contains the text, in any case. */
function searchArtist(grid, text) {
    if (text) {
        grid.filter('Artist', text, grid.getColumnByName('Artist').filters.condition('contains'), true);
    } else {
        grid.clearFilter('Artist');
    }
}

/** Clicks and Space/Enter stay with the buttons, so the grid does not also select or expand the row. */
function keepFromGrid(event) {
    if (!(event instanceof KeyboardEvent) || event.key === ' ' || event.key === 'Enter') {
        event.stopPropagation();
    }
}

/** Marks or unmarks an artist or an album as a favorite. */
function toggleFavorite(grid, key, record) {
    grid.updateRow({ Favorite: !record.Favorite }, key);
}

/** The song shown as playing: Parade Rest, the first song of Second Line Sketches. */
let playingSongId = 49;

/** Plays the song, or pauses it when it is the one playing. */
function togglePlay(grid, song) {
    playingSongId = playingSongId === song.ID ? null : song.ID;
    grid.markForCheck();
}

registerScript('JazzSearchArtist', ({ target: search }) => {
    search.querySelector('.artist-search__clear').hidden = !search.value;
    searchArtist(search.closest('igc-hierarchical-grid'), search.value);
});

// The clear button of the search box.
document.addEventListener('click', ({ target }) => {
    const clearSearch = target instanceof Element && target.closest('.artist-search__clear');
    if (!clearSearch) {
        return;
    }
    const search = clearSearch.closest('igc-input');
    search.value = '';
    clearSearch.hidden = true;
    searchArtist(search.closest('igc-hierarchical-grid'), '');
    search.focus();
});

registerScript('JazzFormatListeners', (listeners) => formatListeners(listeners));
registerScript('JazzFormatRating', (rating) => formatRating(rating));
registerScript('JazzFormatThousands', (count) => formatThousands(count));
registerScript('JazzFormatMinutes', (minutes) => `${minutes} min`);
registerScript('JazzFormatPrice', (price, album) => `${album.Format.includes(',') ? 'from ' : ''}€${price.toFixed(2)}`);
registerScript('JazzFormatTrackNumber', (trackNumber) => `#${trackNumber}`);
registerScript('JazzFormatSongDuration', (seconds) => `${Math.floor(seconds / 60)}:${String(seconds % 60).padStart(2, '0')}`);
registerScript('JazzFormatPercent', (popularity) => `${popularity}%`);

registerScript('JazzArtistTemplate', ({ cell }) => {
    const artist = cell.row.data;
    return html`
        <div class="artist">
            ${artist.Photo
                ? html`<igc-avatar class="artist__avatar" shape="circle" src=${artist.Photo} alt=""></igc-avatar>`
                : html`<igc-avatar class="artist__avatar" shape="circle" initials=${initials(artist.Artist)} aria-hidden="true"></igc-avatar>`}
            <div class="artist__text">
                <span class="artist__name">${artist.Artist}</span>
                <span class="artist__instrument">${artist.Instrument}</span>
            </div>
        </div>
    `;
});

registerScript('JazzStyleTemplate', ({ cell }) => html`
    <igc-chip class="style-chip" .variant=${chipVariants[cell.value]} outlined tabindex="-1">${cell.value}</igc-chip>
`);

registerScript('JazzStatusTemplate', ({ cell }) => html`
    <div class="status">
        <igc-badge class="status__dot" .variant=${dotVariants[cell.value]} dot aria-hidden="true"></igc-badge>
        <span class="status__text">${cell.value}</span>
    </div>
`);

registerScript('JazzTourDatesTemplate', ({ cell }) => {
    const artist = cell.row.data;
    return artist.TourStart && artist.TourEnd
        ? html`
            <div class="tour-dates">
                <igc-icon name="date_range" collection="material" aria-hidden="true"></igc-icon>
                <span>${formatTourDates(new Date(artist.TourStart), new Date(artist.TourEnd))}</span>
            </div>
        `
        : html`<span class="tour-dates tour-dates--none">No dates announced</span>`;
});

registerScript('JazzGrammyAwardsTemplate', ({ cell }) => {
    const artist = cell.row.data;
    return html`
        <div class="two-lines">
            <span class="two-lines__primary">${formatCount(artist.GrammyWins, 'win')}</span>
            <span class="two-lines__secondary">${formatCount(artist.GrammyNominations, 'nomination')}</span>
        </div>
    `;
});

registerScript('JazzMonthlyListenersTemplate', ({ cell }) => {
    const artist = cell.row.data;
    return html`
        <div class="two-lines">
            <span class="two-lines__primary">${formatListeners(artist.MonthlyListeners)}</span>
            <span class="two-lines__secondary">${formatListenersChange(artist.ListenersChange)}</span>
        </div>
    `;
});

registerScript('JazzRatingTemplate', ({ cell }) => html`
    <div class="rating" role="img" aria-label=${`Rated ${formatRating(cell.value)} out of 5`}>
        ${ratingStars(cell.value).map((star) => html`<igc-icon class="rating__star" data-star=${star} name=${star} collection="material"></igc-icon>`)}
        <span class="rating__value" aria-hidden="true">${formatRating(cell.value)}</span>
    </div>
`);

registerScript('JazzArtistActionsTemplate', ({ cell }) => {
    const row = cell.row;
    const artist = row.data;
    return html`
        <div class="actions" @click=${keepFromGrid} @keydown=${keepFromGrid}>
            <igc-icon-button
                class="actions__favorite"
                variant="flat"
                name=${artist.Favorite ? 'favorite' : 'favorite_border'}
                collection="material"
                aria-label=${`Favorite ${artist.Artist}`}
                aria-pressed=${artist.Favorite}
                @click=${() => toggleFavorite(row.grid, row.key, artist)}>
            </igc-icon-button>
            <igc-icon-button
                variant="flat"
                name="delete"
                collection="material"
                aria-label=${`Delete ${artist.Artist}`}
                @click=${() => row.grid.deleteRow(row.key)}>
            </igc-icon-button>
        </div>
    `;
});

registerScript('JazzAlbumTemplate', ({ cell }) => {
    const album = cell.row.data;
    return html`
        <div class="album">
            ${album.Cover
                ? html`<igc-avatar class="album__cover" shape="rounded" src=${album.Cover} alt=""></igc-avatar>`
                : html`<igc-avatar class="album__cover" shape="rounded" aria-hidden="true"><igc-icon name="album" collection="material"></igc-icon></igc-avatar>`}
            <div class="album__text">
                <span class="album__name">${album.Album}</span>
                <span class="album__label">${album.Label}</span>
            </div>
        </div>
    `;
});

registerScript('JazzAwardTemplate', ({ cell }) => (cell.value
    ? html`
        <igc-chip class="award-chip" data-award=${cell.value} .variant=${chipVariants[cell.value]} outlined tabindex="-1">
            <igc-icon slot="prefix" name="star" collection="material" aria-hidden="true"></igc-icon>
            ${cell.value}
        </igc-chip>
    `
    : html`<span class="award--none">No awards</span>`));

registerScript('JazzFormatTemplate', ({ cell }) => html`
    <div class="format-chips">
        ${cell.value.split(', ').map((format) => html`<igc-chip class="format-chip" tabindex="-1">${format}</igc-chip>`)}
    </div>
`);

registerScript('JazzAlbumActionsTemplate', ({ cell }) => {
    const row = cell.row;
    const album = row.data;
    return html`
        <div class="actions" @click=${keepFromGrid} @keydown=${keepFromGrid}>
            <igc-icon-button
                class="actions__favorite"
                variant="flat"
                name=${album.Favorite ? 'favorite' : 'favorite_border'}
                collection="material"
                aria-label=${`Favorite ${album.Album}`}
                aria-pressed=${album.Favorite}
                @click=${() => toggleFavorite(row.grid, row.key, album)}>
            </igc-icon-button>
            <igc-icon-button variant="flat" name="share" collection="material" aria-label=${`Share ${album.Album}`}></igc-icon-button>
        </div>
    `;
});

registerScript('JazzTitleTemplate', ({ cell }) => html`
    <div class="song-title">
        <igc-icon name="music_note" collection="material" aria-hidden="true"></igc-icon>
        <span class="song-title__text">${cell.value}</span>
    </div>
`);

registerScript('JazzTypeTemplate', ({ cell }) => html`
    <div class="status">
        <igc-badge class="status__dot" .variant=${dotVariants[cell.value]} dot aria-hidden="true"></igc-badge>
        <span class="status__text">${cell.value}</span>
    </div>
`);

registerScript('JazzPopularityTemplate', ({ cell }) => html`
    <igc-linear-progress
        class="popularity"
        value=${cell.value}
        hide-label
        animation-duration="0"
        aria-label=${`Popularity ${cell.value}%`}>
    </igc-linear-progress>
`);

registerScript('JazzLikesTemplate', ({ cell }) => html`
    <div class="likes">
        <igc-icon name="favorite" collection="material" aria-hidden="true"></igc-icon>
        <span>${formatThousands(cell.value)}</span>
    </div>
`);

registerScript('JazzPlayTemplate', ({ cell }) => {
    const row = cell.row;
    const song = row.data;
    const playing = song.ID === playingSongId;
    return html`
        <div class="actions" @click=${keepFromGrid} @keydown=${keepFromGrid}>
            <igc-icon-button
                variant="flat"
                name=${playing ? 'pause' : 'play_arrow'}
                collection="material"
                aria-label=${`${playing ? 'Pause' : 'Play'} ${song.Title}`}
                @click=${() => togglePlay(row.grid, song)}>
            </igc-icon-button>
            <igc-icon-button variant="flat" name="repeat" collection="material" aria-label=${`Repeat ${song.Title}`}></igc-icon-button>
        </div>
    `;
});
