namespace ElmaryghyHiba_MVC.Services
{
    public enum ResultatOtp
    {
        Valide,
        Incorrect,
        Expire,
        Bloque
    }

    /// <summary>
    /// Code de vérification (RG13). Pour envoyer de vrais SMS, il suffit d'écrire
    /// une autre classe qui implémente cette interface et de la déclarer dans Program.cs.
    /// </summary>
    public interface IOtpService
    {
        /// <summary>
        /// Envoie un nouveau code. Renvoie le code à afficher si l'envoi est simulé, null sinon.
        /// </summary>
        Task<string?> EnvoyerAsync(string cle, string telephone);
        ResultatOtp Verifier(string cle, string code);
    }
}
