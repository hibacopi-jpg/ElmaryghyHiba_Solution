namespace ElmaryghyHiba_MVC.Models
{
    /// <summary>Réponse d'un service : réussite ou échec, avec un message à afficher.</summary>
    public record ResultatOperation(bool Succes, string Message)
    {
        public static ResultatOperation Ok(string message) => new(true, message);
        public static ResultatOperation Echec(string message) => new(false, message);
    }
}
