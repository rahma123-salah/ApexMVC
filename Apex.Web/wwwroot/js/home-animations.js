// Home page animations
document.addEventListener('DOMContentLoaded', function () {
    // Hero content animation
    const heroContent = document.getElementById('hero-content');
    if (heroContent) {
        setTimeout(() => {
            heroContent.style.opacity = '1';
            heroContent.style.transform = 'translateY(0)';
            heroContent.style.transition = 'all 0.8s ease-out';
        }, 300);
    }

    // Parallax effect for hero background
    window.addEventListener('scroll', function () {
        const parallaxBg = document.getElementById('parallax-bg');
        if (parallaxBg) {
            const scrolled = window.pageYOffset;
            const rate = scrolled * -0.5;
            parallaxBg.style.transform = `translate3d(0px, ${rate}px, 0px)`;
        }
    });

    // Animate service cards on scroll
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver(function (entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.style.animationPlayState = 'running';
            }
        });
    }, observerOptions);

    // Observe service cards
    document.querySelectorAll('.service-card').forEach(card => {
        card.style.animation = 'fade-in 0.6s ease-out forwards';
        card.style.animationPlayState = 'paused';
        observer.observe(card);
    });

    // Observe why choose us image
    const whyChooseImage = document.getElementById('why-choose-image');
    if (whyChooseImage) {
        whyChooseImage.style.animationPlayState = 'paused';
        observer.observe(whyChooseImage);
    }

    // Animate check icons with delay
    document.querySelectorAll('.check-icon').forEach((icon, index) => {
        icon.style.animationDelay = `${index * 0.2}s`;
    });
});