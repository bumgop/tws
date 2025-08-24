document.addEventListener("DOMContentLoaded", () => {
    const layers = document.querySelectorAll(".cloud-layer");

    layers.forEach(layer => {
        const pageHeight = document.documentElement.scrollHeight;
        const heightFactor = pageHeight / window.innerHeight;

        const depth = parseFloat(layer.dataset.depth);
        const numClouds = 10 * heightFactor;

        for (let i = 0; i < numClouds; i++) {
            const cloud = document.createElement("div");
            cloud.classList.add("cloud");
            const imgIndex = Math.ceil(Math.random() * 20);
            cloud.style.backgroundImage = `url('/img/clouds/cloud${imgIndex}.webp')`;

            const width = (20 * depth) + (Math.random() * 15);
            const offsetX = Math.random() * 100;
            const offsetY = Math.random() * 100 * heightFactor;

            cloud.style.width = `${width}vw`;
            cloud.style.aspectRatio = "1";
            cloud.style.backgroundSize = "contain";
            cloud.style.backgroundRepeat = "no-repeat";
            cloud.style.left = `${offsetX}vw`;
            cloud.style.top = `${offsetY}vh`;

            layer.appendChild(cloud);
        }
    });

    window.addEventListener("scroll", () => {
        const scrollTop = window.scrollY;

        layers.forEach(layer => {
            const depth = parseFloat(layer.dataset.depth);
            const offset = scrollTop * depth;

            layer.style.transform = `translateY(${-offset}px)`;
        });
    });
});