document.querySelectorAll(".sidebar nav a").forEach(a => {
  const path = new URL(a.href).pathname;
  const current = location.pathname.toLowerCase();
  const base = path.toLowerCase().replace(/\/index$/, "");
  if ((base === "" || base === "/") ? current === "/" : current === base || current.startsWith(base + "/")) a.classList.add("active");
});
document.querySelectorAll("[data-confirm]").forEach(button => button.addEventListener("click", e => {
  if (!window.confirm(button.dataset.confirm)) e.preventDefault();
}));
document.querySelectorAll("[data-print]").forEach(button => button.addEventListener("click",()=>window.print()));
