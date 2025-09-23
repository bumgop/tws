let selectedThemes = [];
let allThemes = [];

function initializeArchiveFilters() {
    console.log('Initializing archive filters');
    
    // Initialize selected themes from URL
    const urlParams = new URLSearchParams(window.location.search);
    const themesParam = urlParams.get('themes');
    if (themesParam) {
        selectedThemes = themesParam.split(',').map(Number);
    }

    loadThemes().then(() => {
        updateFilterDisplay();
    });

    // Add event listener for apply filters button
    const applyButton = document.getElementById('applyFilters');
    if (applyButton) {
        applyButton.addEventListener('click', function() {
            const params = new URLSearchParams(window.location.search);
            if (selectedThemes.length > 0) {
                params.set('themes', selectedThemes.join(','));
            } else {
                params.delete('themes');
            }
            params.set('page', '1');
            window.location.search = params.toString();
        });
    }
}

async function loadThemes() {
    try {
        const response = await fetch(`/Archive/GetThemeCounts?selectedThemes=${selectedThemes.join(',')}`);
        if (!response.ok) {
            console.error('Failed to fetch themes:', response.status);
            return;
        }
        const themes = await response.json();
        console.log('Fetched themes:', themes);
        
        // Update allThemes for use in other functions
        allThemes = themes;

        const containers = {
            1: document.getElementById('timePeriodThemes'),
            2: document.getElementById('characterThemes'),
            0: document.getElementById('generalThemes')
        };

        Object.values(containers).forEach(container => {
            if (container) container.innerHTML = '';
        });

        themes.filter(theme => theme.count > 0).forEach(theme => {
            const container = containers[theme.type];
            if (!container) return;
            
            const isChecked = selectedThemes.includes(theme.themeId);

            const col = document.createElement('div');
            col.className = 'col-md-4 col-sm-6';
            col.innerHTML = `
                <div class="form-check">
                    <input class="form-check-input" type="checkbox" id="theme_${theme.themeId}" 
                        value="${theme.themeId}" ${isChecked ? 'checked' : ''} 
                        onchange="toggleTheme(${theme.themeId})">
                    <label class="form-check-label" for="theme_${theme.themeId}">
                        ${theme.name} (${theme.count})
                    </label>
                </div>
            `;
            container.appendChild(col);
        });
    } catch (error) {
        console.error('Error loading themes:', error);
    }
}

function toggleTheme(themeId) {
    const index = selectedThemes.indexOf(themeId);
    if (index > -1) {
        selectedThemes.splice(index, 1);
    } else {
        selectedThemes.push(themeId);
    }
    updateFilterDisplay();
    loadThemes(); // Reload to update counts
}

function updateFilterDisplay() {
    const filterCount = document.getElementById('filterCount');
    const selectedFilters = document.getElementById('selectedFilters');
    const modalSelectedFilters = document.getElementById('modalSelectedFilters');

    if (selectedThemes.length > 0) {
        if (filterCount) {
            filterCount.textContent = selectedThemes.length;
            filterCount.style.display = 'inline';
        }

        const badges = selectedThemes.map(id => {
            const theme = allThemes.find(t => t.themeId === id);
            if (!theme) return '';
            const badgeClass = theme.type === 1 ? 'bg-warning text-dark' : 
                            theme.type === 2 ? 'bg-info text-dark' : 'bg-primary';
            return `<span class="badge ${badgeClass}">${theme.name}</span>`;
        }).join(' ');

        if (selectedFilters) selectedFilters.innerHTML = badges;
        if (modalSelectedFilters) modalSelectedFilters.innerHTML = badges;
    } else {
        if (filterCount) filterCount.style.display = 'none';
        if (selectedFilters) selectedFilters.innerHTML = '';
        if (modalSelectedFilters) modalSelectedFilters.innerHTML = '<span class="text-muted">No filters selected</span>';
    }
}

function changePageSize(pageSize) {
    const params = new URLSearchParams(window.location.search);
    params.set('pageSize', pageSize);
    params.set('page', '1');
    window.location.search = params.toString();
}

// Initialize on DOM load and SPA navigation
document.addEventListener('DOMContentLoaded', initializeArchiveFilters);