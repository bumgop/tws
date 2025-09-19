document.addEventListener("DOMContentLoaded", function () {
    // AJAX Pagination
    document.addEventListener("click", function(e) {
        if (e.target.matches(".pagination a")) {
            e.preventDefault();
            const url = e.target.href;
            loadPage(url);
        }
    });
    
    async function loadPage(url) {
        try {
            const response = await fetch(url, {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });
            const html = await response.text();
            const parser = new DOMParser();
            const doc = parser.parseFromString(html, "text/html");
            
            // Update each section
            const sections = ["stories", "themes", "series"];
            sections.forEach(section => {
                const oldSection = document.querySelector(`#${section}-section`);
                const newSection = doc.querySelector(`#${section}-section`);
                if (oldSection && newSection) {
                    oldSection.innerHTML = newSection.innerHTML;
                }
            });
        } catch (err) {
            console.error("Error loading page:", err);
        }
    }

    // Theme management for admin dashboard
    const newThemeForm = document.getElementById("new-theme-form");
    const editThemeForm = document.getElementById("edit-theme-form");
    
    // Handle new theme creation
    if (newThemeForm) {
        newThemeForm.addEventListener("submit", async function (e) {
            e.preventDefault();
            const formData = new FormData(this);
            
            try {
                const response = await fetch("/Admin/Themes/Create", {
                    method: "POST",
                    body: formData
                });
                
                const result = await response.json();
                if (result.success) {
                    location.reload(); // Refresh to show new theme
                } else {
                    alert("Error creating theme");
                }
            } catch (err) {
                alert("Server error");
            }
        });
    }
    
    // Handle theme edit modal population
    const editThemeModal = document.getElementById("editThemeModal");
    if (editThemeModal) {
        editThemeModal.addEventListener("show.bs.modal", function (e) {
            const button = e.relatedTarget;
            const id = button.getAttribute("data-id");
            const name = button.getAttribute("data-name");
            const type = button.getAttribute("data-type");
            
            const form = this.querySelector("#edit-theme-form");
            form.querySelector("input[name='Name']").value = name;
            form.querySelector("#editThemeType").value = type;
            form.dataset.id = id;
        });
    }
    
    // Handle theme edit submission
    if (editThemeForm) {
        editThemeForm.addEventListener("submit", async function (e) {
            e.preventDefault();
            const formData = new FormData(this);
            formData.append("ThemeId", this.dataset.id);
            
            try {
                const response = await fetch("/Admin/Themes/Edit", {
                    method: "POST",
                    body: formData
                });
                
                const result = await response.json();
                if (result.success) {
                    location.reload();
                } else {
                    alert("Error updating theme");
                }
            } catch (err) {
                alert("Server error");
            }
        });
    }
    
    // Handle theme deletion
    document.addEventListener("click", function (e) {
        if (e.target.classList.contains("delete-theme-btn")) {
            const id = e.target.getAttribute("data-id");
            showThemeDeleteModal(id);
        }
    });
    
    async function showThemeDeleteModal(id) {
        try {
            const response = await fetch(`/Admin/Themes/GetThemeStories?id=${id}`);
            const result = await response.json();
            
            if (result.success) {
                document.getElementById("deleteThemeName").textContent = result.themeName;
                const storiesList = document.getElementById("themeStoriesList");
                const storiesUL = document.getElementById("themeStoriesUL");
                const checkbox = document.getElementById("removeThemeFromStories");
                
                const deleteBtn = document.getElementById("confirmDeleteTheme");
                
                if (result.stories.length > 0) {
                    storiesList.classList.remove("d-none");
                    storiesUL.innerHTML = result.stories.map(s => `<li>• ${s.title}</li>`).join("");
                    checkbox.checked = false;
                    deleteBtn.disabled = true;
                    
                    checkbox.onchange = () => {
                        deleteBtn.disabled = !checkbox.checked;
                    };
                } else {
                    storiesList.classList.add("d-none");
                    deleteBtn.disabled = false;
                }
                
                deleteBtn.onclick = () => deleteTheme(id);
                new bootstrap.Modal(document.getElementById("deleteThemeModal")).show();
            }
        } catch (err) {
            alert("Error loading theme details");
        }
    }
    
    async function deleteTheme(id) {
        const removeFromStories = document.getElementById("removeThemeFromStories").checked;
        
        try {
            const response = await fetch("/Admin/Themes/Delete", {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `id=${id}&removeFromStories=${removeFromStories}`
            });
            
            const result = await response.json();
            if (result.success) {
                document.getElementById(`theme-row-${id}`).remove();
                bootstrap.Modal.getInstance(document.getElementById("deleteThemeModal")).hide();
            } else {
                alert(result.message || "Error deleting theme");
            }
        } catch (err) {
            alert("Server error");
        }
    }
    
    // Series management for admin dashboard
    const newSeriesForm = document.getElementById("new-series-form");
    const editSeriesForm = document.getElementById("edit-series-form");
    
    // Handle new series creation
    if (newSeriesForm) {
        newSeriesForm.addEventListener("submit", async function (e) {
            e.preventDefault();
            const formData = new FormData(this);
            
            try {
                const response = await fetch("/Admin/Series/Create", {
                    method: "POST",
                    body: formData
                });
                
                const result = await response.json();
                if (result.success) {
                    location.reload();
                } else {
                    alert("Error creating series");
                }
            } catch (err) {
                alert("Server error");
            }
        });
    }
    
    // Handle series edit modal population
    const editSeriesModal = document.getElementById("editSeriesModal");
    if (editSeriesModal) {
        editSeriesModal.addEventListener("show.bs.modal", function (e) {
            const button = e.relatedTarget;
            const id = button.getAttribute("data-id");
            const name = button.getAttribute("data-name");
            
            const form = this.querySelector("#edit-series-form");
            form.querySelector("input[name='Name']").value = name;
            form.dataset.id = id;
        });
    }
    
    // Handle series edit submission
    if (editSeriesForm) {
        editSeriesForm.addEventListener("submit", async function (e) {
            e.preventDefault();
            const formData = new FormData(this);
            formData.append("SeriesId", this.dataset.id);
            
            try {
                const response = await fetch("/Admin/Series/Edit", {
                    method: "POST",
                    body: formData
                });
                
                const result = await response.json();
                if (result.success) {
                    location.reload();
                } else {
                    alert("Error updating series");
                }
            } catch (err) {
                alert("Server error");
            }
        });
    }
    
    // Handle series deletion
    document.addEventListener("click", function (e) {
        if (e.target.classList.contains("delete-series-btn")) {
            const id = e.target.getAttribute("data-id");
            showSeriesDeleteModal(id);
        }
    });
    
    async function showSeriesDeleteModal(id) {
        try {
            const response = await fetch(`/Admin/Series/GetSeriesStories?id=${id}`);
            const result = await response.json();
            
            if (result.success) {
                document.getElementById("deleteSeriesName").textContent = result.seriesName;
                const storiesList = document.getElementById("seriesStoriesList");
                const storiesUL = document.getElementById("seriesStoriesUL");
                const checkbox = document.getElementById("removeSeriesFromStories");
                
                const deleteBtn = document.getElementById("confirmDeleteSeries");
                
                if (result.stories.length > 0) {
                    storiesList.classList.remove("d-none");
                    storiesUL.innerHTML = result.stories.map(s => `<li>• ${s.title}</li>`).join("");
                    checkbox.checked = false;
                    deleteBtn.disabled = true;
                    
                    checkbox.onchange = () => {
                        deleteBtn.disabled = !checkbox.checked;
                    };
                } else {
                    storiesList.classList.add("d-none");
                    deleteBtn.disabled = false;
                }
                
                deleteBtn.onclick = () => deleteSeries(id);
                new bootstrap.Modal(document.getElementById("deleteSeriesModal")).show();
            }
        } catch (err) {
            alert("Error loading series details");
        }
    }
    
    async function deleteSeries(id) {
        const removeFromStories = document.getElementById("removeSeriesFromStories").checked;
        
        try {
            const response = await fetch("/Admin/Series/Delete", {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: `id=${id}&removeFromStories=${removeFromStories}`
            });
            
            const result = await response.json();
            if (result.success) {
                document.getElementById(`series-row-${id}`).remove();
                bootstrap.Modal.getInstance(document.getElementById("deleteSeriesModal")).hide();
            } else {
                alert(result.message || "Error deleting series");
            }
        } catch (err) {
            alert("Server error");
        }
    }
});