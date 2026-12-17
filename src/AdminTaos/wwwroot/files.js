// Sélecteur de fichiers partagé (sans Firebase) : utilisé pour les documents en prod
// (firebase.js) et, en mode démonstration, pour garder le fichier dans le navigateur.
(function () {
  // Résout avec le File choisi, ou null si l'utilisateur annule.
  function pick(accept) {
    return new Promise((resolve) => {
      const input = document.createElement("input");
      input.type = "file";
      if (accept) input.accept = accept;
      input.style.display = "none";
      document.body.appendChild(input);
      let settled = false;
      const done = (v) => {
        if (settled) return;
        settled = true;
        if (document.body.contains(input)) document.body.removeChild(input);
        resolve(v);
      };
      input.addEventListener("change", () => done(input.files && input.files[0] ? input.files[0] : null), { once: true });
      input.addEventListener("cancel", () => done(null), { once: true });
      // Safari et anciens navigateurs sans « cancel » : au retour du focus, rien de choisi = annulé.
      window.addEventListener("focus", () => setTimeout(() => {
        if (!input.files || input.files.length === 0) done(null);
      }, 500), { once: true });
      input.click();
    });
  }

  function tooBig(file, maxBytes) {
    return new Error(`Fichier trop lourd (${(file.size / 1048576).toFixed(1)} Mo, maximum ${Math.round(maxBytes / 1048576)} Mo)`);
  }

  async function pickLocal(maxBytes) {
    const f = await pick();
    if (!f) return null;
    if (f.size > maxBytes) throw tooBig(f, maxBytes);
    return { name: f.name, size: f.size, type: f.type || null, url: URL.createObjectURL(f) };
  }

  window.taosFiles = { pick, pickLocal, tooBig };
})();
