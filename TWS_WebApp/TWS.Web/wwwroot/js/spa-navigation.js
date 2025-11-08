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
                
                // Set title based on URL path
                const path = new URL(url).pathname.toLowerCase();
                if (path === '/' || path.includes('/home')) {
                    document.title = 'Home Page - This Week\'s Story';
                } else if (path.includes('/archive/story/')) {
                    // For individual stories, we'll need to extract from content
                    const parser = new DOMParser();
                    const doc = parser.parseFromString(html, 'text/html');
                    const h1 = doc.querySelector('h1');
                    const storyTitle = h1 ? h1.textContent : 'Story';
                    document.title = `${storyTitle} - This Week\'s Story`;
                } else if (path.includes('/archive')) {
                    document.title = 'Archive - This Week\'s Story';
                } else if (path.includes('/donate')) {
                    document.title = 'Donations - This Week\'s Story';
                } else if (path.includes('/privacy')) {
                    document.title = 'Privacy - This Week\'s Story';
                } else {
                    document.title = 'This Week\'s Story';
                }
                
                // For AJAX requests, we get partial content
                const currentMain = document.querySelector('#main-content main');
                if (currentMain) {
                    currentMain.innerHTML = html;

                    // Re-initialize Team Carousel if present
                    const carouselContainer = document.querySelector('.team-carousel-container');
                    if (carouselContainer) {
                        if (typeof window.initTeamCarousel === 'function') {
                            window.initTeamCarousel();
                        } else {
                            const script = document.createElement('script');
                            script.src = '/js/team-carousel.js';
                            script.onload = () => {
                                if (typeof window.initTeamCarousel === 'function') {
                                    window.initTeamCarousel();
                                }
                            };
                            document.head.appendChild(script);
                        }
                    }

                    // Re-initialize Staff Detail if present
                    if (typeof window.initStaffDetail === 'function') {
                        window.initStaffDetail();
                    }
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


                
                // Update URL
                if (pushState) {
                    history.pushState({ url }, '', url);
                }
                
                // Scroll to top
                window.scrollTo(0, 0);

                // Re-initialize Every.org button if on Donate page
                if (url.toLowerCase().includes('/donate')) {
                    if (typeof createWidget === 'function') {
                        createWidget();
                    }
                }
                
                // Re-initialize Archive filters if on Archive page
                if (url.toLowerCase().includes('/archive')) {
                    // Load the archive filters script if not already loaded
                    if (typeof initializeArchiveFilters === 'undefined') {
                        const script = document.createElement('script');
                        script.src = '/js/archive-filters.js';
                        script.onload = () => {
                            if (typeof initializeArchiveFilters === 'function') {
                                initializeArchiveFilters();
                            }
                        };
                        document.head.appendChild(script);
                    } else {
                        initializeArchiveFilters();
                    }
                }

                // Dispatch contentLoaded event for other scripts
                document.dispatchEvent(new Event('contentLoaded'));
            }
        } catch (error) {
            // Fallback to full page load
            window.location.href = url;
        }
    }
});