// Lit le QR Code avec la caméra, puis envoie le jeton au serveur.
// La décision (autorisé ou refusé) est toujours prise par le serveur.
(function () {
    const bouton = document.getElementById('demarrer');
    const erreur = document.getElementById('erreur-camera');
    const lecteur = new Html5Qrcode('lecteur');
    let envoye = false;

    bouton.addEventListener('click', async function () {
        bouton.disabled = true;
        erreur.classList.add('d-none');
        try {
            await lecteur.start({ facingMode: 'environment' }, { fps: 10, qrbox: 240 }, function (jeton) {
                if (envoye) return; // un seul envoi, même si la caméra lit plusieurs fois
                envoye = true;
                document.getElementById('jeton').value = jeton;
                document.getElementById('formulaire-scan').submit();
            });
            bouton.classList.add('d-none');
        } catch {
            erreur.textContent = "Caméra indisponible. Autorisez la caméra dans le navigateur, ou saisissez le jeton ci-dessous.";
            erreur.classList.remove('d-none');
            bouton.disabled = false;
        }
    });
})();
