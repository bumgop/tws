document.addEventListener("DOMContentLoaded", function () {
    const themeLists = document.querySelectorAll(".theme-list");
    const selectedThemes = document.getElementById("selectedThemes");
    const searchBox = document.getElementById("themeSearch");
    const errorDiv = document.getElementById("themeError");

    // Only run if we're on a page with theme selection (Create/Edit Story)
    if (!themeLists.length || !selectedThemes) return;

    // ✅ Handle checkbox toggle for all theme lists
    themeLists.forEach(themeList => {
        themeList.addEventListener("change", function (e) {
        if (e.target.classList.contains("theme-checkbox")) {
            const id = e.target.value;
            const name = e.target.nextElementSibling.innerText;

            if (e.target.checked) {
                // add badge with green color for newly selected themes
                const badge = document.createElement("span");
                badge.className = "badge bg-success selected-theme-badge";
                badge.dataset.id = id;
                badge.innerHTML = `${name} <svg class="ms-1 remove-theme" role="button" width="16" height="16" fill="currentColor" viewBox="0 0 16 16"><path d="M2.146 2.854a.5.5 0 1 1 .708-.708L8 7.293l5.146-5.147a.5.5 0 0 1 .708.708L8.707 8l5.147 5.146a.5.5 0 0 1-.708.708L8 8.707l-5.146 5.147a.5.5 0 0 1-.708-.708L7.293 8 2.146 2.854Z"/></svg>`;
                selectedThemes.appendChild(badge);
            } else {
                // remove badge
                selectedThemes.querySelector(`[data-id="${id}"]`)?.remove();
            }
        }
        });
    });

    // ✅ Handle badge remove click
    selectedThemes.addEventListener("click", function (e) {
        if (e.target.classList.contains("remove-theme")) {
            const badge = e.target.closest(".selected-theme-badge");
            const id = badge.dataset.id;
            badge.remove();
            document.getElementById(`theme_${id}`).checked = false;
        }
    });

    // ✅ Live search filter across all tabs
    if (searchBox) {
        searchBox.addEventListener("input", function () {
            const query = searchBox.value.toLowerCase();
            document.querySelectorAll(".theme-list .form-check").forEach(item => {
                const label = item.querySelector("label").innerText.toLowerCase();
                item.style.display = label.includes(query) ? "" : "none";
            });
        });
    }

    // ✅ Handle new theme creation via modal
    document.getElementById("saveThemeBtn")?.addEventListener("click", async function () {
        const name = document.getElementById("newThemeName").value.trim();
        const type = parseInt(document.getElementById("newThemeType").value);
        if (!name) {
            errorDiv.textContent = "Theme name is required.";
            errorDiv.classList.remove("d-none");
            return;
        }


        try {
            const response = await fetch("/Admin/Themes/CreateAjax", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ name, type })
            });

            if (response.ok) {
                const theme = await response.json();

                // add to checkbox list
                const wrapper = document.createElement("div");
                wrapper.className = "form-check";
                wrapper.innerHTML = `
                    <input class="form-check-input theme-checkbox" type="checkbox" value="${theme.themeId}" id="theme_${theme.themeId}" name="SelectedThemeIds" checked />
                    <label class="form-check-label" for="theme_${theme.themeId}">${theme.name}</label>
                `;
                themeList.prepend(wrapper);

                // add badge with green color for newly created themes
                const badge = document.createElement("span");
                badge.className = `badge bg-success selected-theme-badge`;
                badge.dataset.id = theme.themeId;
                badge.innerHTML = `${theme.name} <svg class="ms-1 remove-theme" role="button" width="16" height="16" fill="currentColor" viewBox="0 0 16 16"><path d="M2.146 2.854a.5.5 0 1 1 .708-.708L8 7.293l5.146-5.147a.5.5 0 0 1 .708.708L8.707 8l5.147 5.146a.5.5 0 0 1-.708.708L8 8.707l-5.146 5.147a.5.5 0 0 1-.708-.708L7.293 8 2.146 2.854Z"/></svg>`;
                selectedThemes.appendChild(badge);

                // close modal
                bootstrap.Modal.getInstance(document.getElementById("addThemeModal")).hide();
                document.getElementById("newThemeName").value = "";
                errorDiv.classList.add("d-none");
            } else {
                errorDiv.textContent = result.message || "Error creating theme.";
                errorDiv.classList.remove("d-none");
            }
        } catch (err) {
            errorDiv.textContent = "Server error. Try again later.";
            errorDiv.classList.remove("d-none");
        }
    });
});

document.addEventListener("DOMContentLoaded", function () {
    const seriesSelect = document.getElementById("seriesSelect");
    const seriesDetails = document.getElementById("seriesDetails");
    const selectedSeries = document.getElementById("selectedSeries");

    // Only run if we're on a page with series selection (Create/Edit Story)
    if (!seriesSelect || !seriesDetails || !selectedSeries) return;

    // ✅ Show details when series chosen
    seriesSelect.addEventListener("change", function () {
        if (this.value) {
        seriesDetails.classList.remove("d-none");

    // Update badge
    const name = this.options[this.selectedIndex].text;
    selectedSeries.innerHTML = `
    <span class="badge bg-primary selected-series-badge" data-id="${this.value}">
        ${name} <svg class="ms-1 remove-series" role="button" width="16" height="16" fill="currentColor" viewBox="0 0 16 16"><path d="M2.146 2.854a.5.5 0 1 1 .708-.708L8 7.293l5.146-5.147a.5.5 0 0 1 .708.708L8.707 8l5.147 5.146a.5.5 0 0 1-.708.708L8 8.707l-5.146 5.147a.5.5 0 0 1-.708-.708L7.293 8 2.146 2.854Z"/></svg>
    </span>`;
        } else {
        seriesDetails.classList.add("d-none");
    selectedSeries.innerHTML = "";
        }
    });

    // ✅ Handle badge remove
    selectedSeries.addEventListener("click", function (e) {
        if (e.target.classList.contains("remove-series")) {
        seriesSelect.value = "";
    seriesDetails.classList.add("d-none");
    selectedSeries.innerHTML = "";
        }
    });

    // ✅ Handle new series creation
    document.getElementById("saveSeriesBtn")?.addEventListener("click", async function () {
        const name = document.getElementById("newSeriesName").value.trim();
        const errorDiv = document.getElementById("seriesError");
        
        if (!name) {
            errorDiv.textContent = "Series name is required.";
            errorDiv.classList.remove("d-none");
            return;
        }

        try {
            const response = await fetch("/Admin/Series/CreateAjax", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": document.querySelector('input[name="__RequestVerificationToken"]')?.value
                },
                body: JSON.stringify({name})
            });

            if (response.ok) {
                const series = await response.json();

                // Add to dropdown
                const option = new Option(series.name, series.seriesId, true, true);
                seriesSelect.add(option, 1); // Add after "-- None --" option
                seriesSelect.value = series.seriesId;
                seriesSelect.dispatchEvent(new Event("change"));

                // Close modal
                bootstrap.Modal.getInstance(document.getElementById("newSeriesModal")).hide();
                document.getElementById("newSeriesName").value = "";
                errorDiv.classList.add("d-none");
            } else {
                const result = await response.json();
                errorDiv.textContent = result.message || "Error creating series.";
                errorDiv.classList.remove("d-none");
            }
        } catch (err) {
            errorDiv.textContent = "Server error. Try again later.";
            errorDiv.classList.remove("d-none");
        }
    });
});