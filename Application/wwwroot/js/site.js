(() => {
  'use strict';

  const root = document.documentElement;
  const currentTheme = () =>
    root.getAttribute('data-theme') ||
    (matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');

  document.querySelectorAll('[data-theme-toggle]').forEach(btn => {
    btn.addEventListener('click', () => {
      const next = currentTheme() === 'dark' ? 'light' : 'dark';
      root.setAttribute('data-theme', next);
      try { localStorage.setItem('theme', next); } catch { }
    });
  });

  const navBtn = document.querySelector('[data-nav-toggle]');
  const nav = document.getElementById('site-nav');
  if (navBtn && nav) {
    const setOpen = open => {
      nav.classList.toggle('is-open', open);
      navBtn.setAttribute('aria-expanded', String(open));
      navBtn.setAttribute('aria-label', open ? 'Închide meniul' : 'Deschide meniul');
    };
    navBtn.addEventListener('click', () => setOpen(!nav.classList.contains('is-open')));
    document.addEventListener('keydown', e => { if (e.key === 'Escape') setOpen(false); });
  }

  document.querySelectorAll('[data-toggle-password]').forEach(btn => {
    btn.addEventListener('click', () => {
      const input = btn.parentElement.querySelector('input');
      const show = input.type === 'password';
      input.type = show ? 'text' : 'password';
      btn.textContent = show ? 'Hide' : 'Show';
      btn.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
    });
  });

  const filtersBtn = document.querySelector('[data-filters-toggle]');
  const filters = document.querySelector('.catalog-filters');
  if (filtersBtn && filters) {
    filtersBtn.addEventListener('click', () => {
      const open = filters.classList.toggle('is-open');
      filtersBtn.setAttribute('aria-expanded', String(open));
      filtersBtn.textContent = open ? 'Ascunde filtrele' : 'Filtre';
    });
  }

  document.querySelectorAll('[data-carousel]').forEach(carousel => {
    const track = carousel.querySelector('[data-carousel-track]');
    const scroll = direction =>
      track.scrollBy({ left: direction * track.clientWidth * 0.8, behavior: 'smooth' });
    carousel.querySelector('[data-carousel-prev]').addEventListener('click', () => scroll(-1));
    carousel.querySelector('[data-carousel-next]').addEventListener('click', () => scroll(1));
  });

  document.querySelectorAll('form[data-submit-lock]').forEach(form => {
    form.addEventListener('submit', () => {
      setTimeout(() => {
        if (window.jQuery && window.jQuery(form).valid && !window.jQuery(form).valid()) return;
        const btn = form.querySelector('button[type="submit"]');
        if (btn && !btn.disabled) {
          btn.disabled = true;
          btn.dataset.originalText = btn.textContent;
          btn.textContent = btn.dataset.loadingText || 'Please wait…';
        }
      }, 0);
    });
  });

  window.addEventListener('pageshow', () => {
    document.querySelectorAll('form[data-submit-lock] button[type="submit"]').forEach(btn => {
      if (btn.disabled && btn.dataset.originalText !== undefined) {
        btn.disabled = false;
        btn.textContent = btn.dataset.originalText;
      }
    });
  });
})();