namespace ElmaryghyHiba_MVC.Models
{
    /// <summary>
    /// Réponse d'un service : réussite ou échec, avec un message à afficher.
    /// Champ = nom du champ du formulaire concerné par l'erreur. Id = ligne créée ou modifiée.
    /// </summary>
    public record ResultatOperation(bool Succes, string Message, string? Champ = null, int Id = 0)
    {
        public static ResultatOperation Ok(string message, int id = 0) => new(true, message, null, id);
        public static ResultatOperation Echec(string message, string? champ = null) => new(false, message, champ);
    }
}
