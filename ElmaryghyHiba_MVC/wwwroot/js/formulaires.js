// ZONE 7 : aide à la saisie des formulaires d'abonnement et de paiement.
// Les prix et les dates sont toujours calculés par le serveur.
(function () {
  'use strict';

  // ---------- Abonnement : date de fin et prix ----------
  var numero = 0;
  document.addEventListener('input', function (e) {
    var form = e.target.closest('form[data-abonnement]');
    if (!form) return;
    var v = new FormData(form), moi = ++numero;
    var adresse = new URL(form.dataset.abonnement, location.origin);
    adresse.searchParams.set('typeId', v.get('TypeAbonnementId'));
    adresse.searchParams.set('formule', v.get('Formule'));
    // Autre personne choisie : le serveur propose son premier jour libre
    if (e.target.name === 'AdherentId') adresse.searchParams.set('adherentId', e.target.value);
    else adresse.searchParams.set('debut', v.get('DateDebut'));
    App.demander(adresse.href).then(function (c) {
      if (moi !== numero) return;
      if (c.debut) form.elements.DateDebut.value = c.debut;
      App.un('[data-fin]', form).textContent = c.fin;
      App.un('[data-prix]', form).textContent = c.prix;
    }).catch(App.echec);
  });

  // ---------- Paiement : ce que la personne doit ----------
  function montant(form) {
    var choix = form.elements.Objet.selectedOptions[0];
    form.elements.Montant.value = choix && choix.dataset.montant || '';
  }
  document.addEventListener('change', function (e) {
    var form = e.target.closest('form[data-paiement]');
    if (!form) return;
    if (e.target.name === 'Objet') montant(form);
    if (e.target.name !== 'AdherentId') return;
    var id = e.target.value, liste = form.elements.Objet;
    (id ? App.demander(form.dataset.paiement + '?adherentId=' + id) : Promise.resolve([])).then(function (dus) {
      if (e.target.value !== id) return;
      liste.replaceChildren.apply(liste, dus.map(function (d) {
        var o = new Option(d.texte, d.cle);
        o.dataset.montant = d.montant;
        return o;
      }));
      if (!dus.length) liste.add(new Option(id ? 'Rien à payer : créez d’abord un abonnement' : 'Choisissez d’abord un adhérent', ''));
      montant(form);
    }).catch(App.echec);
  });
})();
