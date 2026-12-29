'use strict';

/* CineVerse ziyaretci sitesi: index.html sablonundan alinan ortak kodlar.
   Sablondaki ornek film listesi (CATALOG) cikarildi, veriler artik veritabanindan geliyor. */

const $ = (sel, ctx = document) => ctx.querySelector(sel);
const $$ = (sel, ctx = document) => Array.from(ctx.querySelectorAll(sel));

function initNavbar() {
    const navbar = $('#site-navbar');
    const collapseEl = $('#primaryNav');
    if (!navbar || !collapseEl) return;

    const update = () => navbar.classList.toggle('is-scrolled', window.scrollY > 40);
    update();
    window.addEventListener('scroll', update, { passive: true });

    collapseEl.addEventListener('show.bs.collapse', () => navbar.classList.add('menu-open'));
    collapseEl.addEventListener('hidden.bs.collapse', () => navbar.classList.remove('menu-open'));
}

function initHeroSlider() {
    const hero = $('#hero');
    if (!hero) return;
    const slides = $$('.hero-slide', hero);
    if (!slides.length) return;
    const indicatorsWrap = $('#heroIndicators');
    const DURATION = 7000;
    let current = 0;
    let timer = null;

    hero.style.setProperty('--hero-duration', `${DURATION}ms`);
    $('#heroTotal').textContent = String(slides.length).padStart(2, '0');

    slides.forEach((slide, i) => {
        const btn = document.createElement('button');
        btn.className = 'hero-indicator';
        btn.type = 'button';
        btn.setAttribute('role', 'tab');
        btn.setAttribute('aria-label', `${i + 1}. film: ${slide.querySelector('.hero-title').textContent.trim()}`);
        btn.innerHTML = '<span class="hero-indicator__fill"></span>';
        btn.addEventListener('click', () => goTo(i, true));
        indicatorsWrap.appendChild(btn);
    });
    const indicators = $$('.hero-indicator', indicatorsWrap);

    function goTo(index, userAction = false) {
        current = (index + slides.length) % slides.length;
        slides.forEach((s, i) => {
            const active = i === current;
            s.classList.toggle('is-active', active);
            s.setAttribute('aria-hidden', String(!active));
            $$('a, button', s).forEach((el) => (el.tabIndex = active ? 0 : -1));
        });
        indicators.forEach((ind, i) => {
            ind.classList.remove('is-active');
            ind.setAttribute('aria-selected', String(i === current));
        });
        // restart indicator animation
        void indicators[current].offsetWidth;
        indicators[current].classList.add('is-active');
        $('#heroCurrent').textContent = String(current + 1).padStart(2, '0');
        if (userAction) hero.classList.remove('is-paused');
        restart();
    }

    function restart() {
        clearTimeout(timer);
        if (!hero.classList.contains('is-paused')) timer = setTimeout(() => goTo(current + 1), DURATION);
    }

    function pause() { hero.classList.add('is-paused'); clearTimeout(timer); }
    function resume() { hero.classList.remove('is-paused'); goTo(current); }

    $('#heroPrev').addEventListener('click', () => goTo(current - 1, true));
    $('#heroNext').addEventListener('click', () => goTo(current + 1, true));

    hero.addEventListener('focusin', (e) => { if (e.target.matches(':focus-visible')) pause(); });
    hero.addEventListener('focusout', (e) => { if (!hero.contains(e.relatedTarget)) resume(); });
    document.addEventListener('visibilitychange', () => (document.hidden ? pause() : resume()));

    // Keyboard support
    hero.addEventListener('keydown', (e) => {
        if (e.key === 'ArrowLeft') goTo(current - 1, true);
        if (e.key === 'ArrowRight') goTo(current + 1, true);
    });

    // Touch swipe support
    let startX = 0, startY = 0;
    hero.addEventListener('touchstart', (e) => { startX = e.touches[0].clientX; startY = e.touches[0].clientY; }, { passive: true });
    hero.addEventListener('touchend', (e) => {
        const dx = e.changedTouches[0].clientX - startX;
        const dy = e.changedTouches[0].clientY - startY;
        if (Math.abs(dx) > 50 && Math.abs(dx) > Math.abs(dy)) goTo(current + (dx < 0 ? 1 : -1), true);
    }, { passive: true });

    goTo(0);
}

function initContentRows() {
    $$('.content-row__track').forEach((track) => {
        const row = track.closest('.content-row');
        const prev = $(`[data-row-prev="${track.id}"]`);
        const next = $(`[data-row-next="${track.id}"]`);

        const updateState = () => {
            const max = track.scrollWidth - track.clientWidth - 4;
            const atStart = track.scrollLeft <= 4;
            const atEnd = track.scrollLeft >= max;
            if (prev) prev.disabled = atStart;
            if (next) next.disabled = atEnd;
            row.classList.toggle('can-prev', !atStart);
            row.classList.toggle('can-next', !atEnd);
        };

        const scrollByPage = (dir) => track.scrollBy({ left: dir * track.clientWidth * 0.85, behavior: 'smooth' });

        if (prev) prev.addEventListener('click', () => scrollByPage(-1));
        if (next) next.addEventListener('click', () => scrollByPage(1));
        track.addEventListener('scroll', updateState, { passive: true });
        window.addEventListener('resize', updateState);
        updateState();
    });
}

function initRevealOnScroll() {
    const items = $$('.reveal');
    if (!('IntersectionObserver' in window)) { items.forEach((el) => el.classList.add('is-visible')); return; }
    const io = new IntersectionObserver((entries) => {
        entries.forEach((entry) => {
            if (entry.isIntersecting) { entry.target.classList.add('is-visible'); io.unobserve(entry.target); }
        });
    }, { threshold: 0.08 });
    items.forEach((el) => io.observe(el));
}

function initBackToTop() {
    const btn = $('#backToTop');
    if (!btn) return;
    const update = () => btn.classList.toggle('is-visible', window.scrollY > window.innerHeight * 0.9);
    window.addEventListener('scroll', update, { passive: true });
    btn.addEventListener('click', () => window.scrollTo({ top: 0, behavior: 'smooth' }));
    update();
}

function initImageFallbacks() {
    const handle = (img) => {
        const holder = img.closest('.poster-card__media, .hero-slide__media, .featured-banner__media, .genre-card');
        if (!holder) { img.style.visibility = 'hidden'; return; }
        if (!holder.dataset.fallbackTitle) holder.dataset.fallbackTitle = '';
        holder.classList.add('img-fallback');
    };
    document.addEventListener('error', (e) => { if (e.target.tagName === 'IMG') handle(e.target); }, true);
    $$('img').forEach((img) => { if (img.complete && img.naturalWidth === 0 && img.getAttribute('src')) handle(img); });
}

document.addEventListener('DOMContentLoaded', () => {
    initImageFallbacks();
    initNavbar();
    initHeroSlider();
    initContentRows();
    initBackToTop();
    initRevealOnScroll();
});
