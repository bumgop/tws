document.addEventListener('DOMContentLoaded', () => {
    // Intercept navigation links
    document.addEventListener('click', (e) => {
        const link = e.target.closest('a');
        if (link && link.href && !link.hasAttribute('target') && !link.href.includes('#') && link.href.startsWith(window.location.origin) && !link.href.includes('/Admin/')) {
            e.preventDefault();
            loadPage(link.href);
        }
    });

    // Handle browser back/forward
    window.addEventListener('popstate', (e) => {
        if (e.state && e.state.url) {
            loadPage(e.state.url, false);
        }
    });

    async function loadPage(url, pushState = true) {
        try {
            // Get full page to extract sections
            const response = await fetch(url);
            
            if (response.ok) {
                const html = await response.text();
                const parser = new DOMParser();
                const doc = parser.parseFromString(html, 'text/html');
                
                // Update main content
                const newMain = doc.querySelector('#main-content main');
                const currentMain = document.querySelector('#main-content main');
                if (newMain && currentMain) {
                    currentMain.innerHTML = newMain.innerHTML;
                }
                
                // Update UniqueFooter section
                const newFooter = doc.querySelector('#unique-footer');
                const currentFooter = document.querySelector('#unique-footer');
                if (newFooter && currentFooter) {
                    currentFooter.innerHTML = newFooter.innerHTML;
                }
                
                // Update Scripts section
                const newScripts = doc.querySelector('#page-scripts');
                const currentScripts = document.querySelector('#page-scripts');
                if (currentScripts) {
                    currentScripts.innerHTML = newScripts ? newScripts.innerHTML : '';
                }

                // Update title
                const newTitle = doc.querySelector('title');
                if (newTitle) {
                    document.title = newTitle.textContent;
                }
                
                // Update URL
                if (pushState) {
                    history.pushState({ url }, '', url);
                }
                
                // Scroll to top
                window.scrollTo(0, 0);

                // Re-initialize Every.org button if on Donate page
                if (url.toLowerCase().includes('/donate')) {
                    createEveryOrgButton();
                }
            }
        } catch (error) {
            // Fallback to full page load
            window.location.href = url;
        }
    }

    function createEveryOrgButton() {
            everyDotOrgDonateButton.createButton({
                selector: '#every-donate-btn',
            });
            everyDotOrgDonateButton.createButton({
                selector: '#every-donate-btn',
                nonprofitSlug: "this-weeks-story",
            });
        }
        if (window.everyDotOrgDonateButton) {
            createWidget();
        } else {
            document.getElementById("every-donate-btn-js").onload = createWidget;
        }
    }
});