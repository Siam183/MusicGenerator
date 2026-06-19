// Keeps track of the current page.
let currentPage = 1;

// Indicates whether more pages are available.
let hasNextPage = true;

// Prevents multiple requests while loading.
let isLoading = false;

// Tracks the current view.
let currentView = "table";

document.addEventListener("DOMContentLoaded", () => {

    loadSongs();

    // Reload when the region changes.
    document
        .getElementById("locale")
        .addEventListener("change", reloadSongs);

    // Reload when the seed changes.
    document
        .getElementById("seed")
        .addEventListener("change", reloadSongs);

    // Reload while the likes value changes.
    document
        .getElementById("likes")
        .addEventListener("input", reloadSongs);

    // Generate a random seed.
    document
        .getElementById("randomSeed")
        .addEventListener("click", generateRandomSeed);

    // Switch between table and gallery.
    document
    .getElementById("tableViewBtn")
    .addEventListener("click", showTableView);

    document
    .getElementById("galleryViewBtn")
    .addEventListener("click", showGalleryView);

    document
    .getElementById("previousPage")
    .addEventListener("click", previousPage);
    
    document
    .getElementById("nextPage")
    .addEventListener("click", nextPage);

});

// Loads songs from the API.
async function loadSongs(append = false) {

    if (isLoading) {
        return;
    }

    isLoading = true;

    document.getElementById("loadingIndicator").style.display = "block";

    try {

        const seed = document.getElementById("seed").value;
        const locale = document.getElementById("locale").value;
        const likes = document.getElementById("likes").value;

        const response = await fetch(
            `/api/songs?page=${currentPage}&seed=${seed}&locale=${locale}&likes=${likes}`
        );

        const data = await response.json();

        hasNextPage = data.hasNextPage;

        document.getElementById("pageNumber").textContent =
    `Page ${currentPage}`;
    document.getElementById("previousPage").disabled =
    currentPage === 1;
    
    document.getElementById("nextPage").disabled =
    !hasNextPage;

        if (currentView === "table") {

    renderTable(data.songs, append);} 
    else {

    renderGallery(data.songs, append);} 

    }
    catch (error) {

        console.error("Failed to load songs.", error);

    }
    finally {

        document.getElementById("loadingIndicator").style.display = "none";
        isLoading = false;

    }

}

// Displays songs in the table.
function renderTable(songs, append) {

    const tbody = document.getElementById("songsBody");

    if (!append) {
        tbody.innerHTML = "";
    }

    songs.forEach(song => {

        // Main song row.
        const row = document.createElement("tr");
        row.classList.add("song-row");

        row.innerHTML = `
            <td>${song.index}</td>

            <td>
                <img
                    src="${song.coverUrl}"
                    alt="Album Cover"
                    class="album-cover"
                    loading="lazy">
            </td>

            <td>${song.title}</td>
            <td>${song.artist}</td>
            <td>${song.album}</td>
            <td>${song.genre}</td>
            <td>${song.likes}</td>
        `;

        // Hidden details row.
        const detailsRow = document.createElement("tr");
        detailsRow.classList.add("details-row");
        detailsRow.style.display = "none";

        detailsRow.innerHTML = `
            <td colspan="7">

                <div class="song-details">

                    <img
                        src="${song.coverUrl}"
                        class="cover-large"
                        alt="Album Cover">

                    <div class="song-info">

                        <h5>${song.title}</h5>

                        <p><strong>${song.artist}</strong></p>

                        <p>${song.review}</p>

                        <button
                        class="btn btn-primary btn-sm play-button">
                        ▶ Play Preview
                        </button>
                        <audio
                        class="preview-player"
                        controls
                        style="display:none;">
                        </audio>

                    </div>

                </div>

            </td>
        `;

        row.addEventListener("click", () => {

        detailsRow.style.display =
            detailsRow.style.display === "none"
            ? "table-row"
            : "none";

        });

        const playButton = detailsRow.querySelector(".play-button");
        const audioEl = detailsRow.querySelector(".preview-player");

        playButton.addEventListener("click", async event => {
            // Prevent expanding/collapsing.
            event.stopPropagation();

            if (!audioEl.src) {
                // First time: fetch generated WAV from server.
                const seed = document.getElementById("seed").value;
                const page = currentPage;
                const index = song.index;

                try {
                    playButton.disabled = true;
                    playButton.textContent = 'Loading...';

                    const resp = await fetch(`/api/music?seed=${seed}&page=${page}&index=${index}`);
                    if (!resp.ok) throw new Error('Failed to fetch preview');

                    const arr = await resp.arrayBuffer();
                    const blob = new Blob([arr], { type: 'audio/wav' });

                    // Revoke previous object URL if present to avoid leaks.
                    if (audioEl._objectUrl) {
                        try { URL.revokeObjectURL(audioEl._objectUrl); } catch (e) { /* ignore */ }
                        audioEl._objectUrl = null;
                    }

                    const objectUrl = URL.createObjectURL(blob);
                    audioEl._objectUrl = objectUrl;
                    audioEl.src = objectUrl;
                    audioEl.style.display = '';

                    // Revoke the object URL when audio is unloaded or ended to free memory.
                    const revoke = () => {
                        if (audioEl._objectUrl) {
                            try { URL.revokeObjectURL(audioEl._objectUrl); } catch (e) { }
                            audioEl._objectUrl = null;
                        }
                    };

                    audioEl.addEventListener('ended', revoke, { once: true });
                    audioEl.addEventListener('pause', () => { /* keep URL so user can resume */ });

                    await audioEl.play();
                }
                catch (err) {
                    console.error('Preview error', err);
                    alert('Failed to load preview.');
                }
                finally {
                    playButton.disabled = false;
                    playButton.textContent = '▶ Play Preview';
                }
            }
            else {
                // Toggle play/pause.
                if (audioEl.paused) audioEl.play(); else audioEl.pause();
            }
        });

        tbody.appendChild(row);
        tbody.appendChild(detailsRow);

    });

}

// Displays songs as gallery cards.
function renderGallery(songs, append) {

    const container = document.getElementById("galleryContainer");

    if (!append) {
        container.innerHTML = "";
    }

    songs.forEach(song => {

        const card = document.createElement("div");

        card.className = "col-md-4 col-lg-3";

        card.innerHTML = `
            <div class="card h-100 shadow-sm">

                <img
                    src="${song.coverUrl}"
                    class="card-img-top"
                    alt="Album Cover">

                <div class="card-body">

                    <h5 class="card-title">
                        ${song.title}
                    </h5>

                    <p class="mb-1">
                        <strong>Artist:</strong><br>
                        ${song.artist}
                    </p>

                    <p class="mb-1">
                        <strong>Album:</strong><br>
                        ${song.album}
                    </p>

                    <p class="mb-1">
                        <strong>Genre:</strong>
                        ${song.genre}
                    </p>

                    <p class="mb-0">
                        ❤️ ${song.likes}
                    </p>

                </div>

            </div>
        `;

        container.appendChild(card);

    });

}

// Generates a random positive 64-bit seed.
function generateRandomSeed() {

    const seed =
        (BigInt(Math.floor(Math.random() * 1000000000)) << 32n) |
        BigInt(Math.floor(Math.random() * 4294967295));

    document.getElementById("seed").value = seed.toString();

    reloadSongs();

}

// Shows the table view.
function showTableView() {

    currentView = "table";

    document.getElementById("tableView").style.display = "block";
    document.getElementById("galleryView").style.display = "none";
    document.getElementById("paginationControls").style.display = "flex";
    document.getElementById("tableViewBtn")
        .classList.replace("btn-outline-primary", "btn-primary");
    document.getElementById("galleryViewBtn")
        .classList.replace("btn-primary", "btn-outline-primary");

}

// Shows the gallery view.
function showGalleryView() {

    currentView = "gallery";

    document.getElementById("tableView").style.display = "none";
    document.getElementById("galleryView").style.display = "block";
    document.getElementById("paginationControls").style.display = "none";
    document.getElementById("galleryViewBtn")
        .classList.replace("btn-outline-primary", "btn-primary");
    document.getElementById("tableViewBtn")
        .classList.replace("btn-primary", "btn-outline-primary");
    
    if (document.getElementById("galleryContainer").children.length === 0) {

    loadSongs();
}
}

// Loads the previous page in Table View.
function previousPage() {

    if (currentView !== "table") {
        return;
    }

    if (currentPage === 1) {
        return;
    }

    currentPage--;

    loadSongs();

}

// Loads the next page in Table View.
function nextPage() {

    if (currentView !== "table") {
        return;
    }

    if (!hasNextPage) {
        return;
    }

    currentPage++;

    loadSongs();

}

// Resets the current view and reloads songs.
function reloadSongs() {

    currentPage = 1;
    hasNextPage = true;

    document.getElementById("songsBody").innerHTML = "";
    document.getElementById("galleryContainer").innerHTML = "";

    // Return gallery to the top.
    window.scrollTo(0, 0);

    loadSongs();

}

// Infinite scrolling only in Gallery View.
window.addEventListener("scroll", () => {

    // Don't load more songs in Table View.
    if (currentView !== "gallery") {
        return;
    }

    if (!hasNextPage || isLoading) {
        return;
    }

    const reachedBottom =
        window.innerHeight + window.scrollY >=
        document.documentElement.scrollHeight - 150;

    if (!reachedBottom) {
        return;
    }

    currentPage++;

    loadSongs(true);

});
