// ZONE 7 : éléments communs aux espaces gérant et adhérent.
// Le serveur envoie des pages complètes. Ce fichier évite de les recharger :
// - data-fenetre="/adresse" : ouvre un formulaire du serveur dans une fenêtre
// - data-poster="/adresse"  : envoie une action (avec une confirmation si data-titre est présent)
// - data-filtres            : recharge la liste quand un filtre change
// - data-zone="nom"         : morceau de page remplacé après une action
(function () {
  'use strict';

  function un(s, r) { return (r || document).querySelector(s); }
  function tous(s, r) { return Array.from((r || document).querySelectorAll(s)); }
  // À utiliser pour tout texte venant d'une personne avant de l'insérer dans une page
  function esc(t) {
    return String(t == null ? '' : t).replace(/[&<>"']/g, function (c) {
      return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
    });
  }

  // ---------- Menu sur téléphone ----------
  var barre = un('.lateral'), bouton = un('.lateral-bouton');
  bouton.addEventListener('click', function () {
    var ouvert = barre.classList.toggle('ouvert');
    bouton.setAttribute('aria-expanded', String(ouvert));
    bouton.textContent = ouvert ? 'Fermer' : 'Menu';
  });

  // ---------- Messages courts en bas de l'écran ----------
  function effacerPlusTard(p) { setTimeout(function () { p.remove(); }, 4500); }
  function message(texte) {
    var p = document.createElement('p');
    p.textContent = texte;
    un('.messages').append(p);
    effacerPlusTard(p);
  }
  tous('.messages p').forEach(effacerPlusTard);

  // ---------- Échanges avec le serveur ----------
  // corps vide : lecture (GET). Sinon envoi (POST). La réponse est du JSON ou un morceau de page.
  function demander(url, corps) {
    return fetch(url, { method: corps ? 'POST' : 'GET', body: corps, headers: { 'X-Requested-With': 'XMLHttpRequest' } }).then(function (r) {
      if (r.status === 401) { location.reload(); return new Promise(function () { }); } // session terminée : page de connexion
      if (!r.ok) throw new Error('Erreur ' + r.status);
      return (r.headers.get('Content-Type') || '').indexOf('json') >= 0 ? r.json() : r.text();
    });
  }
  function echec() { message('Le serveur ne répond pas. Rechargez la page, puis réessayez.'); }
  // Données d'un envoi sans formulaire, avec le jeton anti-CSRF
  function donnees(valeurs) {
    var d = new FormData(un('#sortie'));
    Object.keys(valeurs || {}).forEach(function (k) { d.set(k, valeurs[k]); });
    return d;
  }

  // Recharge les zones de la page. Seule la dernière demande compte si on tape vite.
  var numero = 0;
  function rafraichir(adresse) {
    var moi = ++numero;
    return demander(adresse || location.href).then(function (html) {
      if (moi !== numero) return;
      if (adresse) history.replaceState(null, '', adresse);
      var page = new DOMParser().parseFromString(html, 'text/html');
      tous('[data-zone]').forEach(function (zone) {
        var neuve = un('[data-zone="' + zone.dataset.zone + '"]', page);
        if (neuve) zone.innerHTML = neuve.innerHTML;
      });
    }).catch(echec);
  }

  // ---------- Filtres et « Afficher plus » ----------
  var filtres = un('[data-filtres]'), attente;
  function filtrer() {
    var adresse = new URL(location.pathname, location.origin);
    new FormData(filtres).forEach(function (v, k) { if (v) adresse.searchParams.set(k.toLowerCase(), v); });
    rafraichir(adresse.href);
  }
  if (filtres) {
    filtres.addEventListener('input', function (e) {
      clearTimeout(attente);
      attente = setTimeout(filtrer, e.target.type === 'search' ? 250 : 0);
    });
    filtres.addEventListener('submit', function (e) { e.preventDefault(); clearTimeout(attente); filtrer(); });
  }

  // ---------- Fenêtres ----------
  function fenetre(html, surEnvoi) {
    var d = document.createElement('dialog'), avant = document.activeElement;
    d.className = 'fenetre';
    // Retire la fenêtre tout de suite, puis rend le focus au bouton d'origine
    function fermer() {
      if (!d.isConnected) return;
      d.close();
      d.remove();
      if (avant && avant.isConnected) avant.focus();
    }
    function remplir(contenu) {
      d.innerHTML = contenu;
      d.setAttribute('aria-label', un('h2', d).textContent);
      if (window.jQuery && jQuery.validator) jQuery.validator.unobtrusive.parse(d);
      var invalide = un('.input-validation-error', d);
      if (invalide) invalide.focus();
    }
    d.addEventListener('click', function (e) {
      if (e.target.closest('[data-annuler]')) { e.preventDefault(); fermer(); }
    });
    d.addEventListener('submit', function (e) {
      e.preventDefault();
      var form = e.target;
      if (!surEnvoi) return fermer();
      if (window.jQuery && jQuery.validator && !jQuery(form).valid()) return;
      var valider = un('[type="submit"]', form);
      valider.disabled = true; // un double clic n'envoie qu'une fois
      surEnvoi(form).then(function (r) {
        if (typeof r === 'string') return remplir(r); // le serveur a refusé : formulaire avec les erreurs
        fermer();
        return conclure(r);
      }).catch(function () { valider.disabled = false; echec(); });
    });
    d.addEventListener('close', fermer); // touche Échap
    document.body.append(d);
    remplir(html);
    d.showModal();
  }
  function boite(titre, corps, valider) {
    return '<form novalidate><h2>' + esc(titre) + '</h2><div class="fenetre-corps">' + corps + '</div><div class="fenetre-actions">' +
      '<button class="bouton bouton-filet" type="button" data-annuler>' + (valider ? 'Annuler' : 'Fermer') + '</button>' +
      (valider ? '<button class="bouton bouton-danger" type="submit">' + esc(valider) + '</button>' : '') + '</div></form>';
  }
  // Réponse d'une action réussie : { url }, { message } ou { verdict }
  function conclure(r) {
    if (r.url) { location.href = r.url; return; }
    if (r.message) message(r.message);
    if (r.verdict) fenetre(boite('Contrôle manuel', verdict(r.verdict) + '<p class="aide">Ce contrôle est enregistré dans l’historique.</p>'));
    return rafraichir();
  }

  // ---------- Résultat d'un contrôle d'accès, en vert ou en rouge ----------
  function verdict(r) {
    return '<div class="verdict ' + (r.autorise ? 'verdict-oui' : 'verdict-non') + '">' +
      '<p class="condense verdict-titre">' + (r.autorise ? 'Accès autorisé' : 'Accès refusé') + '</p>' +
      (r.motif ? '<p class="verdict-motif">' + esc(r.motif) + '</p>' : '') +
      (r.nom ? '<div class="verdict-personne"><span class="initiales condense" aria-hidden="true">' + esc(r.initiales) + '</span><div><strong>' + esc(r.nom) + '</strong>' +
        (r.abonnement ? '<span>' + esc(r.abonnement) + '</span>' : '') + '</div></div>' : '') +
      '<p class="verdict-moment">' + esc(r.moment) + '</p></div>';
  }

  // ---------- Boutons ----------
  document.addEventListener('click', function (e) {
    var b = e.target.closest('[data-fenetre], [data-poster], [data-suite], [data-imprimer], [data-export]');
    if (!b) return;
    var x = b.dataset;
    if (x.fenetre) demander(x.fenetre).then(function (html) { fenetre(html, function (form) { return demander(form.action, new FormData(form)); }); }).catch(echec);
    else if (x.poster && x.titre) fenetre(boite(x.titre, '<p>' + esc(x.texte) + '</p>', x.valider), function () { return demander(x.poster, donnees()); });
    else if (x.poster) {
      b.disabled = true;
      demander(x.poster, donnees()).then(conclure).catch(echec).finally(function () { b.disabled = false; });
    } else if (x.suite) {
      var adresse = new URL(location.href);
      adresse.searchParams.set(x.parametre, x.suite);
      rafraichir(adresse.href);
    } else if (x.imprimer !== undefined) window.print();
    else { // export : mêmes filtres que la liste
      b.search = location.search;
      message(parseInt(un('[data-zone="compte"]').textContent, 10) + ' paiements exportés.');
    }
  });

  window.App = { un: un, tous: tous, demander: demander, donnees: donnees, message: message, echec: echec, verdict: verdict };
})();
