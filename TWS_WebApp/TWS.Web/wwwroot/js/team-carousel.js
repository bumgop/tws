class TeamCarousel {
    constructor(container) {
        this.container = container;
        this.carousel = container.querySelector('.team-carousel');
        this.cards = Array.from(container.querySelectorAll('.team-card'));
        this.totalCards = this.cards.length;
        this.currentIndex = 0;
        this.autoRotateInterval = null;
        this.isDragging = false;
        this.startX = 0;
        this.dragDistance = 0;
        this.isAnimating = false; // Animation lock

        this.init();
    }

    init() {
        this.updateCarousel();
        this.setupEventListeners();
        this.startAutoRotation();
    }

    setupEventListeners() {
        // Mouse events
        this.carousel.addEventListener('mousedown', this.handleMouseDown.bind(this));
        document.addEventListener('mousemove', this.handleMouseMove.bind(this));
        document.addEventListener('mouseup', this.handleMouseUp.bind(this));

        // Touch events
        this.carousel.addEventListener('touchstart', this.handleTouchStart.bind(this));
        document.addEventListener('touchmove', this.handleTouchMove.bind(this), { passive: false });
        document.addEventListener('touchend', this.handleTouchEnd.bind(this));

        // Card click events
        this.cards.forEach((card, index) => {
            card.addEventListener('click', (e) => {
                if (!this.isDragging && !this.isAnimating) {
                    this.rotateToCard(index);
                }
            });
        });

        // Pause auto-rotation on hover
        this.container.addEventListener('mouseenter', () => this.stopAutoRotation());
        this.container.addEventListener('mouseleave', () => this.startAutoRotation());
    }

    handleMouseDown(e) {
        e.preventDefault();
        if (this.isAnimating) return;
        this.isDragging = true;
        this.startX = e.clientX;
        this.dragDistance = 0;
        this.stopAutoRotation();
        this.carousel.style.cursor = 'grabbing';
    }

    handleMouseMove(e) {
        if (!this.isDragging || this.isAnimating) return;
        this.dragDistance = e.clientX - this.startX;
        if (Math.abs(this.dragDistance) > 150) {
            if (this.dragDistance > 0) {
                this.rotatePrevious();
            } else {
                this.rotateNext();
            }
            this.startX = e.clientX;
            this.dragDistance = 0;
        }
    }

    handleMouseUp() {
        if (!this.isDragging) return;
        this.isDragging = false;
        this.carousel.style.cursor = 'grab';
        setTimeout(() => this.startAutoRotation(), 2000);
    }

    handleTouchStart(e) {
        if (this.isAnimating) return;
        const touch = e.touches[0];
        this.isDragging = true;
        this.startX = touch.clientX;
        this.dragDistance = 0;
        this.stopAutoRotation();
    }

    handleTouchMove(e) {
        if (!this.isDragging || this.isAnimating) return;
        e.preventDefault();
        const touch = e.touches[0];
        this.dragDistance = touch.clientX - this.startX;
        if (Math.abs(this.dragDistance) > 150) {
            if (this.dragDistance > 0) {
                this.rotatePrevious();
            } else {
                this.rotateNext();
            }
            this.startX = touch.clientX;
            this.dragDistance = 0;
        }
    }

    handleTouchEnd() {
        if (!this.isDragging) return;
        this.isDragging = false;
        setTimeout(() => this.startAutoRotation(), 2000);
    }

    rotateToCard(cardIndex) {
        if (this.isAnimating || cardIndex === this.currentIndex) return;
        this.isAnimating = true;
        this.currentIndex = cardIndex;
        this.updateCarousel();
    }

    rotateNext() {
        if (this.isAnimating) return;
        this.isAnimating = true;
        this.currentIndex = (this.currentIndex + 1) % this.totalCards;
        this.updateCarousel();
    }

    rotatePrevious() {
        if (this.isAnimating) return;
        this.isAnimating = true;
        this.currentIndex = (this.currentIndex - 1 + this.totalCards) % this.totalCards;
        this.updateCarousel();
    }

    updateCarousel() {
        const positions = ['side-left', 'center-left', 'center', 'center-right', 'side-right'];
        const total = this.totalCards;

        // First, remove all classes
        this.cards.forEach((card) => {
            positions.forEach(pos => card.classList.remove(pos));
            card.classList.remove('offscreen');
            card.style.pointerEvents = 'none';
            card.style.zIndex = '0';
        });

        // Handle single card case
        if (total === 1) {
            this.cards[0].classList.add('center');
            this.cards[0].style.pointerEvents = 'auto';
            this.cards[0].style.zIndex = '3';
            this.isAnimating = false;
            return;
        }

        // Handle two card case - only show center card
        if (total === 2) {
            this.cards[this.currentIndex].classList.add('center');
            this.cards[this.currentIndex].style.pointerEvents = 'auto';
            this.cards[this.currentIndex].style.zIndex = '3';
            const otherIndex = (this.currentIndex + 1) % 2;
            this.cards[otherIndex].classList.add('offscreen');
            this.isAnimating = false;
            return;
        }

        // Assign classes and z-index for visible cards
        let visibleIndices = [];
        for (let i = -2; i <= 2; i++) {
            let pos = (this.currentIndex + i + total) % total;
            visibleIndices.push(pos);
            let card = this.cards[pos];
            let className = positions[i + 2];
            card.classList.add(className);
            card.style.pointerEvents = (i === 0) ? 'auto' : 'none';
            card.style.zIndex = (i === 0) ? '3' : (i === -1 || i === 1) ? '2' : '1';
        }

        // Hide all other cards (backmost)
        this.cards.forEach((card, idx) => {
            if (!visibleIndices.includes(idx)) {
                card.classList.add('offscreen');
            }
        });

        // Listen for transition end on the center card to unlock animation
        const centerCard = this.cards[this.currentIndex];
        const unlock = () => {
            this.isAnimating = false;
            centerCard.removeEventListener('transitionend', unlock);
        };
        centerCard.addEventListener('transitionend', unlock, { once: true });
    }

    startAutoRotation() {
        this.stopAutoRotation();
        this.autoRotateInterval = setInterval(() => {
            if (!this.isDragging && !this.isAnimating) {
                this.rotateNext();
            }
        }, 4000);
    }

    stopAutoRotation() {
        if (this.autoRotateInterval) {
            clearInterval(this.autoRotateInterval);
            this.autoRotateInterval = null;
        }
    }
}

// Expose for SPA navigation re-init
window.initTeamCarousel = function () {
    const carouselContainer = document.querySelector('.team-carousel-container');
    if (!carouselContainer) return;

    if (carouselContainer._carouselInstance) {
        carouselContainer._carouselInstance.stopAutoRotation();
    }

    const cards = carouselContainer.querySelectorAll('.team-card');
    if (cards.length === 0) return;

    carouselContainer._carouselInstance = new TeamCarousel(carouselContainer);
};

window.initTestimonialCarousel = function () {
    const carouselContainer = document.querySelector('.testimonial-carousel-container');
    if (!carouselContainer) return;

    if (carouselContainer._carouselInstance) {
        carouselContainer._carouselInstance.stopAutoRotation();
    }

    const cards = carouselContainer.querySelectorAll('.team-card');
    if (cards.length === 0) return;

    carouselContainer._carouselInstance = new TeamCarousel(carouselContainer);
};

document.addEventListener('DOMContentLoaded', () => {
    window.initTeamCarousel();
    window.initTestimonialCarousel();
});
document.addEventListener('contentLoaded', () => {
    window.initTeamCarousel();
    window.initTestimonialCarousel();
});
window.addEventListener('load', () => {
    window.initTeamCarousel();
    window.initTestimonialCarousel();
});

setInterval(() => {
    const teamContainer = document.querySelector('.team-carousel-container');
    if (teamContainer && !teamContainer._carouselInstance) {
        window.initTeamCarousel();
    }
    const testimonialContainer = document.querySelector('.testimonial-carousel-container');
    if (testimonialContainer && !testimonialContainer._carouselInstance) {
        window.initTestimonialCarousel();
    }
}, 200);