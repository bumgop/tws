document.addEventListener("DOMContentLoaded", () => {
    const layers = document.querySelectorAll(".cloud-layer");
    const cacheKey = 'cloudLayers';
    
    // Try to load cached clouds
    const cached = localStorage.getItem(cacheKey);
    if (cached && !window.cloudsInitialized) {
        const cloudData = JSON.parse(cached);
        layers.forEach((layer, index) => {
            if (cloudData[index]) {
                layer.innerHTML = cloudData[index];
            }
        });
        window.cloudsInitialized = true;
    } else if (!window.cloudsInitialized) {
        // Generate new clouds
        const cloudData = [];
        layers.forEach((layer, index) => {
            const depth = parseFloat(layer.dataset.depth);
            const numClouds = Math.floor(12 + (Math.random() * 8));

            for (let i = 0; i < numClouds; i++) {
                const cloud = document.createElement("div");
                cloud.classList.add("cloud");
                const imgIndex = Math.ceil(Math.random() * 20);
                cloud.style.backgroundImage = `url('/img/clouds/cloud${imgIndex}.webp')`;

                const width = (20 * depth) + (Math.random() * 15);
                const offsetX = Math.random() * 100;
                const offsetY = Math.random() * 100;

                cloud.style.width = `${width}vw`;
                cloud.style.aspectRatio = "1";
                cloud.style.backgroundSize = "contain";
                cloud.style.backgroundRepeat = "no-repeat";
                cloud.style.left = `${offsetX}vw`;
                cloud.style.top = `${offsetY}vh`;

                layer.appendChild(cloud);
            }
            cloudData[index] = layer.innerHTML;
        });
        
        // Cache the generated clouds
        localStorage.setItem(cacheKey, JSON.stringify(cloudData));
        window.cloudsInitialized = true;
    }

    // Parallax scroll handler
    window.addEventListener("scroll", () => {
        const scrollTop = window.scrollY;
        layers.forEach(layer => {
            const depth = parseFloat(layer.dataset.depth);
            const offset = scrollTop * depth;
            layer.style.transform = `translateY(${-offset}px)`;
        });
    });
});