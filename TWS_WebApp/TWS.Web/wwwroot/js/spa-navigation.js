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
            // Request partial view for SPA navigation
            const response = await fetch(url, {
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            });
            
            if (response.ok) {
                const html = await response.text();
                
                // For AJAX requests, we get partial content
                const currentMain = document.querySelector('#main-content main');
                if (currentMain) {
                    currentMain.innerHTML = html;
                }
                
                // Handle UniqueFooter section - only show on home page
                const currentFooter = document.querySelector('#unique-footer');
                const isHomePage = url.toLowerCase().includes('/home') || url === window.location.origin + '/';
                
                if (currentFooter) {
                    if (isHomePage) {
                        // Load the UniqueFooter content for home page
                        fetch('/Home/Index')
                            .then(res => res.text())
                            .then(fullHtml => {
                                const parser = new DOMParser();
                                const doc = parser.parseFromString(fullHtml, 'text/html');
                                const footerContent = doc.querySelector('#unique-footer');
                                if (footerContent) {
                                    currentFooter.innerHTML = footerContent.innerHTML;
                                }
                            });
                    } else {
                        currentFooter.innerHTML = '';
                    }
                }

                // Update title
                const urlParts = url.split('/');
                const controller = urlParts[urlParts.length - 2] || 'Home';
                document.title = `${controller} - This Week's Story`;
                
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
});