// EG18 : graphiques du tableau de bord avec Chart.js.
// Les chiffres viennent du serveur, dans l'attribut data-points de chaque canvas.
(function () {
    const couleur = '#257de0';
    Chart.defaults.font.family = getComputedStyle(document.body).fontFamily;
    Chart.defaults.color = '#52514e';

    function dessiner(id, type, optionsAxes, serie) {
        const canvas = document.getElementById('graphique-' + id);
        const points = JSON.parse(canvas.dataset.points);
        new Chart(canvas, {
            type: type,
            data: {
                labels: points.map(p => p.Libelle),
                datasets: [Object.assign({ data: points.map(p => p.Valeur), backgroundColor: couleur }, serie)]
            },
            options: Object.assign({
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: { legend: { display: false }, tooltip: { displayColors: false } }
            }, optionsAxes)
        });
    }

    const valeurs = { beginAtZero: true, ticks: { precision: 0, maxTicksLimit: 5 }, grid: { color: '#e9ecef' }, border: { display: false } };
    const categories = { grid: { display: false } };
    const barres = { borderRadius: 4, maxBarThickness: 24 };

    dessiner('revenus', 'bar', { scales: { x: categories, y: valeurs } }, barres);
    dessiner('adherents', 'line', { scales: { x: categories, y: valeurs } },
        { borderColor: couleur, borderWidth: 2, pointRadius: 4 });
    dessiner('statuts', 'bar', {
        indexAxis: 'y',
        interaction: { mode: 'index', axis: 'y', intersect: false },
        scales: { x: valeurs, y: categories }
    }, barres);
})();
