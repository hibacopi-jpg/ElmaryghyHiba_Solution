namespace ElmaryghyHiba_MVC.Services
{
    public interface IQrCodeService
    {
        /// <summary>Jeton aléatoire de 256 bits (RG12 en demande au moins 128).</summary>
        string GenererJeton();

        /// <summary>Code personnel « Z7-XXXXXXX-... » de 140 bits, lisible par une personne (RG12).</summary>
        string GenererCode();

        /// <summary>Accepte un code recopié à la main : minuscules et espaces sont corrigés.</summary>
        string NormaliserCode(string? code);

        /// <summary>Empreinte SHA-256 : on peut vérifier un jeton, mais pas le retrouver.</summary>
        string Hacher(string jeton);

        /// <summary>Image PNG du QR Code, utilisable directement dans une balise img.</summary>
        string GenererImage(string contenu);

        /// <summary>Crée un nouveau QR personnel et révoque les anciens (RG12, EG19).</summary>
        Task CreerQrPersonnelAsync(int adherentId);
        Task RevoquerAsync(int adherentId);

        /// <summary>Jeton du QR valide de l'adhérent, ou null s'il n'en a pas.</summary>
        Task<string?> LireJetonPersonnelAsync(int adherentId);
    }
}
