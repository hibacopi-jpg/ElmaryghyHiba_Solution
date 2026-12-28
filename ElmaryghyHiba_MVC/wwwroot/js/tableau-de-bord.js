// ZONE 7 : graphiques du tableau de bord. Les chiffres sont calculés par DashboardService et écrits dans la page.
(function () {
  'use strict';
  var donnees = JSON.parse(document.getElementById('donnees-graphiques').textContent);

  Chart.defaults.font.family = 'Archivo, Arial, sans-serif';
  Chart.defaults.font.size = 13;
  Chart.defaults.color = '#3d3d38';
  if (matchMedia('(prefers-reduced-motion: reduce)').matches) Chart.defaults.animation = false;

  // Écrit la valeur au bout de chaque barre
  var valeursAuBout = {
    id: 'valeursAuBout',
    afterDatasetsDraw: function (g) {
      var c = g.ctx, horizontal = g.options.indexAxis === 'y';
      c.save();
      c.fillStyle = '#111111';
      c.font = '700 13px Archivo, Arial, sans-serif';
      c.textAlign = horizontal ? 'left' : 'center';
      c.textBaseline = horizontal ? 'middle' : 'bottom';
      g.getDatasetMeta(0).data.forEach(function (b, i) {
        c.fillText(String(g.data.datasets[0].data[i]).replace('.', ','), b.x + (horizontal ? 7 : 0), b.y - (horizontal ? 0 : 5));
      });
      c.restore();
    }
  };
  function barres(id, points, o) {
    var noms = points.map(function (p) { return p.nom; }), valeurs = points.map(function (p) { return p.valeur; }), couleurs = points.map(function (p) { return p.couleur; });
    var horizontal = o.horizontal, axeNoms = { grid: { display: false }, border: { color: '#111111' }, ticks: { color: '#111111' } };
    var axeValeurs = { beginAtZero: true, display: false, grace: '22%' };
    var toile = document.getElementById(id);
    toile.setAttribute('role', 'img');
    toile.setAttribute('aria-label', o.titre + ' : ' + noms.map(function (n, i) { return n + ' ' + valeurs[i] + o.unite; }).join(', '));
    new Chart(toile, {
      type: 'bar', plugins: [valeursAuBout],
      data: { labels: noms, datasets: [{ data: valeurs, backgroundColor: couleurs, borderColor: '#111111', borderWidth: couleurs.map(function (x) { return x === '#ffd100' ? 1.5 : 0; }), maxBarThickness: horizontal ? 22 : 46, borderSkipped: false }] },
      options: {
        indexAxis: horizontal ? 'y' : 'x', maintainAspectRatio: false, layout: { padding: { right: horizontal ? 28 : 0 } },
        scales: horizontal ? { y: axeNoms, x: axeValeurs } : { x: axeNoms, y: axeValeurs },
        plugins: { legend: { display: false }, tooltip: { displayColors: false, backgroundColor: '#111111', cornerRadius: 0, callbacks: { label: function (x) { return x.formattedValue + o.unite; } } } }
      }
    });
  }

  barres('g-revenus', donnees.revenus, { titre: 'Revenus en dirhams', unite: ' DH' });
  barres('g-statuts', donnees.statuts, { titre: 'Nombre d’adhérents par statut', unite: '', horizontal: true });
  barres('g-jours', donnees.jours, { titre: 'Entrées moyennes par jour', unite: ' entrées' });
})();
