
document.addEventListener('DOMContentLoaded', () => {
    const path = window.location.pathname.toLowerCase();
    document.querySelectorAll('.navbar a').forEach(link => {
        const href = (link.getAttribute('href') || '').toLowerCase();
        if (!href || href === '#') return;
        if (href === '/' && path === '/') {
            link.classList.add('active');
        } else if (href !== '/' && path.startsWith(href)) {
            link.classList.add('active');
        }
    });
});