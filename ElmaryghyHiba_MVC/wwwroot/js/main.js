// ZONE 7, site public : menu, statut du jour, calcul du prix, galerie, contact, connexion.
// Les textes, les prix et les horaires sont écrits par le serveur (vues Razor).
(function () {
  'use strict';
  document.documentElement.classList.add('js');
  var un = function (s, r) { return (r || document).querySelector(s); };
  var tous = function (s, r) { return Array.from((r || document).querySelectorAll(s)); };

  // ---------- Menu sur téléphone ----------
  var bouton = un('.menu-bouton'), menu = un('#menu');
  function basculerMenu(ouvert) {
    menu.classList.toggle('ouvert', ouvert);
    bouton.setAttribute('aria-expanded', String(ouvert));
    bouton.textContent = ouvert ? 'Fermer' : 'Menu';
  }
  bouton.addEventListener('click', function () { basculerMenu(!menu.classList.contains('ouvert')); });
  document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape' && menu.classList.contains('ouvert')) { basculerMenu(false); bouton.focus(); }
  });

  // ---------- Statut du jour : calculé par le serveur (HomeController.Statut), relu toutes les minutes ----------
  function actualiserStatut() {
    fetch('/Home/Statut').then(function (r) { return r.ok ? r.json() : null; }).then(function (s) {
      if (!s) return;
      tous('[data-statut]').forEach(function (e) {
        if (e.textContent !== s.texte) e.textContent = s.texte;
        e.classList.toggle('est-ouvert', s.ouvert);
      });
      tous('[data-jour]').forEach(function (e) {
        var actuel = Number(e.dataset.jour) === s.jour;
        e.classList.toggle('aujourdhui', actuel);
        if (actuel) e.setAttribute('aria-current', 'date'); else e.removeAttribute('aria-current');
      });
    }).catch(function () { /* pas de connexion : on garde le texte affiché */ });
  }
  if (un('[data-statut]')) setInterval(actualiserStatut, 60000);

  // ---------- Tarifs : calcul du premier mois ----------
  var calcul = un('[data-calcul]');
  if (calcul) {
    var NOMS = { musculation: 'Musculation / cardio', taekwondo: 'Taekwondo', complet: 'Musculation / cardio + taekwondo' };
    var nombre = function (t) { return Number(t.replace(/\s/g, '').replace(',', '.')); };
    var dh = function (n) { return n.toLocaleString('fr-FR').replace(/\s/g, '\u00a0') + '\u00a0DH'; };
    var calculer = function () {
      var f = calcul.elements.formule.value, mois = nombre(f === 'musculation' ? calcul.dataset.mensuel : calcul.dataset[f]);
      un('[data-calcul-nom]').textContent = NOMS[f] + ', un mois';
      un('[data-calcul-mois]').textContent = mois;
      un('[data-calcul-total]').textContent = dh(nombre(calcul.dataset.inscription) + mois);
      un('[data-calcul-suite]').textContent = dh(mois);
      un('[data-calcul-wa]').href = calcul.dataset.whatsapp + '?text=' + encodeURIComponent("Bonjour, je voudrais m'inscrire à ZONE 7. Formule : " + NOMS[f] + '.');
    };
    calcul.addEventListener('change', calculer);
    calculer();
  }

  // ---------- Galerie : photo en grand ----------
  var vue = un('.agrandie');
  if (vue) {
    var photos = tous('[data-photo]'), index = 0;
    var montrer = function (i) {
      index = (i + photos.length) % photos.length;
      var source = un('img', photos[index]), grande = un('img', vue);
      grande.src = source.getAttribute('src');
      grande.alt = source.alt;
      un('p', vue).textContent = (index + 1) + ' / ' + photos.length + ' : ' + source.alt;
    };
    photos.forEach(function (b, i) { b.addEventListener('click', function () { montrer(i); vue.showModal(); }); });
    un('[data-prec]').addEventListener('click', function () { montrer(index - 1); });
    un('[data-suiv]').addEventListener('click', function () { montrer(index + 1); });
    un('[data-fermer]').addEventListener('click', function () { vue.close(); });
    vue.addEventListener('close', function () { photos[index].focus(); });
    vue.addEventListener('keydown', function (e) {
      if (e.key === 'ArrowLeft') montrer(index - 1);
      if (e.key === 'ArrowRight') montrer(index + 1);
    });
  }

  // ---------- Erreurs de formulaire, sous le champ concerné ----------
  function signaler(champ, message) {
    var id = champ.id + '-erreur', e = document.getElementById(id);
    if (!message) { if (e) e.remove(); champ.removeAttribute('aria-invalid'); champ.removeAttribute('aria-describedby'); return false; }
    if (!e) { e = document.createElement('p'); e.id = id; e.className = 'erreur'; champ.after(e); }
    e.textContent = message;
    champ.setAttribute('aria-invalid', 'true');
    champ.setAttribute('aria-describedby', id);
    return true;
  }

  // ---------- Contact : le formulaire ouvre WhatsApp ----------
  var contact = un('[data-contact]');
  if (contact) {
    contact.addEventListener('submit', function (e) {
      e.preventDefault();
      var c = contact.elements;
      var erreurs = [
        signaler(c.nom, c.nom.value.trim().length < 2 && 'Écrivez votre nom.') && c.nom,
        signaler(c.message, c.message.value.trim().length < 5 && 'Écrivez votre message.') && c.message
      ].filter(Boolean);
      if (erreurs.length) return erreurs[0].focus();
      var texte = 'Bonjour, je suis ' + c.nom.value.trim() + '.\nSujet : ' + c.sujet.value + '\n' + c.message.value.trim();
      window.open(contact.dataset.whatsapp + '?text=' + encodeURIComponent(texte), '_blank', 'noopener');
    });
  }

  // ---------- Connexion : les boutons « Remplir » écrivent un compte de démonstration ----------
  var connexion = un('[data-connexion]');
  if (connexion) {
    tous('.demo button').forEach(function (b) {
      b.addEventListener('click', function () {
        connexion.elements.Identifiant.value = b.dataset.id;
        connexion.elements.MotDePasse.value = b.dataset.mdp;
        un('[type="submit"]', connexion).focus();
      });
    });
  }

  // ---------- Bouton WhatsApp flottant (caché sur le premier écran de l'accueil) et apparition légère ----------
  var blocs = tous('.apparait'), flottant = un('.wa-flottant'), hero = un('#accueil');
  if (!('IntersectionObserver' in window)) { blocs.forEach(function (b) { b.classList.add('visible'); }); return; }
  if (flottant && hero) {
    new IntersectionObserver(function (x) { flottant.classList.toggle('discret', x[x.length - 1].isIntersecting); }, { rootMargin: '-64px 0px 0px' }).observe(hero);
  }
  var observateur = new IntersectionObserver(function (entrees) {
    entrees.forEach(function (e) { if (e.isIntersecting) { e.target.classList.add('visible'); observateur.unobserve(e.target); } });
  }, { rootMargin: '0px 0px -40px' });
  blocs.forEach(function (b) { observateur.observe(b); });
})();
