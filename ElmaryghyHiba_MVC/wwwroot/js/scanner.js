// ZONE 7 : contrôle à l'entrée. Caméra, saisie du code, image, et outils de démonstration.
// Ce fichier lit seulement le code. C'est le serveur (AccesService) qui décide si l'accès est autorisé.
(function () {
  'use strict';
  var adresses = App.un('.scanner').dataset;
  var zone = App.un('[data-resultat]'), lecteur = App.un('#lecteur'), boutonCamera = App.un('[data-camera]'), erreurCamera = App.un('[data-erreur-camera]');
  var scan = null, marche = false, dernier = { code: '', quand: 0 };

  // Envoie en POST, avec le jeton anti-CSRF, puis affiche la réponse en grand
  function envoyer(adresse, valeurs) {
    App.demander(adresse, App.donnees(valeurs)).then(function (r) {
      zone.innerHTML = App.verdict(r) + (r.simulation ? '<p class="note">Simulation</p>' : '');
      if (window.innerWidth < 900) zone.scrollIntoView({ block: 'start' });
    }).catch(App.echec);
  }
  function controler(code, camera) { envoyer(adresses.controler, { code: code, camera: camera }); }

  // ---------- Caméra ----------
  function erreur(texte) { erreurCamera.textContent = texte || ''; erreurCamera.hidden = !texte; }
  function lecture(code) {
    // Le même QR reste devant la caméra : on ne le compte qu'une fois toutes les 5 secondes
    if (code === dernier.code && Date.now() - dernier.quand < 5000) { dernier.quand = Date.now(); return; }
    dernier = { code: code, quand: Date.now() };
    controler(code, true);
    if (navigator.vibrate) navigator.vibrate(80);
  }
  function arreter() {
    if (!marche) return;
    marche = false;
    scan.stop().then(function () { lecteur.hidden = true; boutonCamera.textContent = 'Démarrer la caméra'; });
  }
  boutonCamera.addEventListener('click', function () {
    if (marche) return arreter();
    erreur('');
    if (!window.isSecureContext || !navigator.mediaDevices) {
      return erreur('La caméra marche seulement avec une adresse en https:// ou en localhost. Utilisez le code écrit sous le QR.');
    }
    boutonCamera.disabled = true;
    lecteur.hidden = false;
    scan = scan || new Html5Qrcode('lecteur');
    scan.start({ facingMode: 'environment' }, {
      fps: 10, qrbox: function (l, h) { var c = Math.floor(Math.min(l, h) * 0.75); return { width: Math.max(c, 50), height: Math.max(c, 50) }; }
    }, lecture).then(function () {
      marche = true;
      boutonCamera.textContent = 'Arrêter la caméra';
    }).catch(function (e) {
      lecteur.hidden = true;
      var t = String(e);
      erreur(/NotAllowed|Permission/i.test(t) ? 'Autorisez la caméra dans votre navigateur, puis réessayez.'
        : /NotFound|Requested device/i.test(t) ? 'Aucune caméra trouvée. Utilisez le code écrit sous le QR.'
          : "La caméra n'a pas démarré. Fermez les autres applications qui l'utilisent, puis réessayez.");
    }).finally(function () { boutonCamera.disabled = false; });
  });
  window.addEventListener('pagehide', arreter);

  // ---------- Saisie du code ----------
  App.un('[data-saisie]').addEventListener('submit', function (e) {
    e.preventDefault();
    var champ = e.target.elements.code;
    if (!champ.value.trim()) return champ.focus();
    controler(champ.value, false);
    champ.value = '';
    champ.focus({ preventScroll: true });
  });

  // ---------- Image ----------
  App.un('#s-image').addEventListener('change', function (e) {
    var fichier = e.target.files[0];
    if (!fichier) return;
    erreur('');
    if (marche) arreter();
    scan = scan || new Html5Qrcode('lecteur');
    scan.scanFile(fichier, false).then(function (code) { controler(code, false); })
      .catch(function () { erreur('Aucun QR Code lisible dans cette image.'); })
      .finally(function () { e.target.value = ''; });
  });

  // ---------- Démonstration : autre jour, autre heure ----------
  var jour = App.un('#s-jour'), heure = App.un('#s-heure');
  function etatHeure() { heure.disabled = !jour.value; }
  jour.addEventListener('change', etatHeure);
  etatHeure();
  App.un('[data-liste-essais]').addEventListener('click', function (e) {
    var b = e.target.closest('button');
    if (b) envoyer(adresses.essayer, { adherentId: b.dataset.adherent, jour: jour.value, heure: jour.value ? heure.value : '' });
  });
})();
