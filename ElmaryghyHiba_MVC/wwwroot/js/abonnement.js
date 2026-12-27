// RG03 : propose la date de fin et le prix quand on choisit un type ou une date de début.
// Le serveur refait le même calcul si les champs sont vides : ce script n'est qu'un confort.
(function () {
    const type = document.getElementById('TypeAbonnementId');
    const debut = document.getElementById('DateDebut');
    const fin = document.getElementById('DateFin');
    const prix = document.getElementById('Prix');

    function proposerFin() {
        const mois = Number(type.selectedOptions[0]?.dataset.mois);
        if (!mois || !debut.value) return;

        const [annee, m, jour] = debut.value.split('-').map(Number);
        // Même règle que AddMonths en C# : le 31 janvier + 1 mois donne le dernier jour de février
        const dernierJour = new Date(Date.UTC(annee, m - 1 + mois + 1, 0)).getUTCDate();
        const date = new Date(Date.UTC(annee, m - 1 + mois, Math.min(jour, dernierJour)));
        date.setUTCDate(date.getUTCDate() - 1);
        fin.value = date.toISOString().slice(0, 10);
    }

    type.addEventListener('change', function () {
        proposerFin();
        prix.value = type.selectedOptions[0]?.dataset.prix ?? '';
    });
    debut.addEventListener('change', proposerFin);
})();
