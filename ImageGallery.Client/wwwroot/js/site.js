const homeCarousel = document.getElementById("homeCarousel");
if (homeCarousel && homeCarousel.querySelectorAll(".carousel-item").length > 1) {
    const carousel = new bootstrap.Carousel(homeCarousel, { interval: 5000 });
    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
    const updateCarouselMotion = () => reducedMotion.matches ? carousel.pause() : carousel.cycle();
    reducedMotion.addEventListener("change", updateCarouselMotion);
    updateCarouselMotion();
}
