class TestimonialCarousel {
    constructor(container) {
        this.container = container;
        this.track = container.querySelector('.testimonial-track');
        this.cards = Array.from(container.querySelectorAll('.testimonial-card'));
        this.scrollSpeed = 0.5;
        this.scrollPosition = 0;
        this.isPaused = false;
        this.animationFrame = null;
        this.cardWidth = 400;
        this.gap = 32;
        
        this.init();
    }

    init() {
        if (this.cards.length === 0) return;
        
        this.duplicateCards();
        this.setupEventListeners();
        this.startScrolling();
    }

    duplicateCards() {
        const originalCount = this.cards.length;
        const totalWidth = originalCount * (this.cardWidth + this.gap);
        
        for (let i = 0; i < originalCount * 2; i++) {
            const clone = this.cards[i % originalCount].cloneNode(true);
            this.track.appendChild(clone);
        }
    }

    setupEventListeners() {
        this.container.addEventListener('mouseenter', () => {
            this.isPaused = true;
            this.snapToCenter();
        });

        this.container.addEventListener('mouseleave', () => {
            this.isPaused = false;
        });
    }

    snapToCenter() {
        const containerCenter = this.container.offsetWidth / 2;
        const cards = Array.from(this.track.children);
        let closestCard = null;
        let closestDistance = Infinity;

        cards.forEach(card => {
            const rect = card.getBoundingClientRect();
            const containerRect = this.container.getBoundingClientRect();
            const cardCenter = rect.left - containerRect.left + rect.width / 2;
            const distance = Math.abs(cardCenter - containerCenter);

            if (distance < closestDistance) {
                closestDistance = distance;
                closestCard = card;
            }
        });

        if (closestCard) {
            const rect = closestCard.getBoundingClientRect();
            const containerRect = this.container.getBoundingClientRect();
            const cardCenter = rect.left - containerRect.left + rect.width / 2;
            const offset = cardCenter - containerCenter;
            
            this.scrollPosition -= offset;
            this.track.style.transition = 'transform 0.3s ease-out';
            this.track.style.transform = `translateX(${this.scrollPosition}px)`;
            setTimeout(() => { this.track.style.transition = 'none'; }, 300);
        }
    }

    startScrolling() {
        const scroll = () => {
            if (!this.isPaused) {
                this.scrollPosition -= this.scrollSpeed;
                
                const singleSetWidth = this.cards.length * (this.cardWidth + this.gap);
                
                if (Math.abs(this.scrollPosition) >= singleSetWidth) {
                    this.scrollPosition += singleSetWidth;
                }
                
                this.track.style.transform = `translateX(${this.scrollPosition}px)`;
            }
            
            this.updateFadeEffect();
            this.animationFrame = requestAnimationFrame(scroll);
        };
        
        scroll();
    }

    updateFadeEffect() {
        const containerRect = this.container.getBoundingClientRect();
        const fadeDistance = 100;
        
        Array.from(this.track.children).forEach(card => {
            const rect = card.getBoundingClientRect();
            const cardCenter = rect.left + rect.width / 2;
            const containerLeft = containerRect.left;
            const containerRight = containerRect.right;
            
            let opacity = 1;
            
            if (cardCenter < containerLeft + fadeDistance) {
                opacity = Math.max(0, (cardCenter - containerLeft) / fadeDistance);
            } else if (cardCenter > containerRight - fadeDistance) {
                opacity = Math.max(0, (containerRight - cardCenter) / fadeDistance);
            }
            
            card.style.opacity = opacity;
        });
    }

    destroy() {
        if (this.animationFrame) {
            cancelAnimationFrame(this.animationFrame);
        }
    }
}

window.initTestimonialCarousel = function() {
    const container = document.querySelector('.testimonial-carousel-container');
    if (!container) return;

    if (container._carouselInstance) {
        container._carouselInstance.destroy();
    }

    const cards = container.querySelectorAll('.testimonial-card');
    if (cards.length === 0) return;

    container._carouselInstance = new TestimonialCarousel(container);
};

document.addEventListener('DOMContentLoaded', () => {
    window.initTestimonialCarousel();
});

document.addEventListener('contentLoaded', () => {
    window.initTestimonialCarousel();
});

window.addEventListener('load', () => {
    window.initTestimonialCarousel();
});
