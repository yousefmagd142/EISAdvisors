document.addEventListener('scroll',()=>{
  document.querySelectorAll('.reveal').forEach(el=>{
    const r=el.getBoundingClientRect();
    if(r.top<window.innerHeight-60) el.classList.add('show');
  });
});
document.querySelectorAll('[data-tilt]').forEach(el=>{
  el.addEventListener('mousemove', (e)=>{
    const r = el.getBoundingClientRect();
    const x = (e.clientX - r.left) / r.width - 0.5;
    const y = (e.clientY - r.top) / r.height - 0.5;
    const rotX = (-y * 6).toFixed(2);
    const rotY = ( x * 6).toFixed(2);
    el.style.transform = `perspective(700px) rotateX(${rotX}deg) rotateY(${rotY}deg) translateY(-6px)`;
  });
  el.addEventListener('mouseleave', ()=>{ el.style.transform = 'translateY(0)'; });
});
// --- Reveal that also runs on load (not just on scroll) ---
function revealCheck() {
    const threshold = window.innerHeight - 60; // slightly above fold
    document.querySelectorAll('.reveal').forEach(el => {
        const r = el.getBoundingClientRect();
        if (r.top < threshold) el.classList.add('show');
    });
}

window.addEventListener('DOMContentLoaded', () => {
    // only after DOM is ready do we enable the animated state
    document.body.classList.add('reveal-ready');
    revealCheck();
});
window.addEventListener('load', revealCheck);
window.addEventListener('scroll', revealCheck, { passive: true });
window.addEventListener('resize', revealCheck);
