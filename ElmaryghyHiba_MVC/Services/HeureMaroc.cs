namespace ElmaryghyHiba_MVC.Services
{
    /// <summary>
    /// Les dates-heures sont stockées en UTC dans la base et affichées à l'heure du Maroc.
    /// </summary>
    public static class HeureMaroc
    {
        private static readonly TimeZoneInfo Fuseau = TimeZoneInfo.FindSystemTimeZoneById("Africa/Casablanca");

        /// <summary>Date du jour au Maroc (sans l'heure).</summary>
        public static DateTime Aujourdhui => DepuisUtc(DateTime.UtcNow).Date;

        public static DateTime DepuisUtc(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Fuseau);

        public static DateTime VersUtc(DateTime heureLocale) =>
            TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(heureLocale, DateTimeKind.Unspecified), Fuseau);
    }
}
