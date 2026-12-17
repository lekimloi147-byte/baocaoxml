/* Dùng chung: menu trên điện thoại, số đếm tăng dần, nội dung hiện dần khi cuộn tới */
(() => {
  const giam = matchMedia('(prefers-reduced-motion:reduce)').matches;

  const nut = document.querySelector('.nut-menu'), menu = nut && document.getElementById(nut.getAttribute('aria-controls'));
  if (nut) {
    const dat = mo => { menu.classList.toggle('mo', mo); nut.setAttribute('aria-expanded', mo); };
    nut.onclick = e => { e.stopPropagation(); dat(!menu.classList.contains('mo')); };
    document.addEventListener('click', e => { if (!menu.contains(e.target)) dat(false); });
    document.addEventListener('keydown', e => { if (e.key === 'Escape') dat(false); });
  }

  window.demSo = (o, den) => {
    const tu = +o.dataset.gt || 0, dau = performance.now(); o.dataset.gt = den;
    if (giam || document.hidden) { o.textContent = den.toLocaleString('vi-VN'); return; }
    const buoc = n => { const u = Math.min(1, (n - dau) / 900), e = 1 - (1 - u) ** 3; o.textContent = Math.round(tu + (den - tu) * e).toLocaleString('vi-VN'); if (u < 1 && +o.dataset.gt === den) requestAnimationFrame(buoc); };
    requestAnimationFrame(buoc);
  };
  document.querySelectorAll('[data-dem]').forEach(o => demSo(o, +o.dataset.dem));

  if ("IntersectionObserver" in window && !giam) {
    const ds = [...document.querySelectorAll(".hien-dan")].filter(x => x.getBoundingClientRect().top > innerHeight);
    const io = new IntersectionObserver(l => l.filter(x => x.isIntersecting).forEach((x, i) => { setTimeout(() => x.target.classList.remove("cho"), i * 60); io.unobserve(x.target); }));
    ds.forEach(x => { x.classList.add("cho"); io.observe(x); });
  }
})();
