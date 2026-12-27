using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace ElmaryghyHiba_MVC.Services
{
    /// <summary>
    /// Version simulée : aucun SMS n'est envoyé, le code est affiché à l'écran en développement.
    /// Les codes restent en mémoire : ils disparaissent si l'application redémarre.
    /// </summary>
    public class OtpSimuleService : IOtpService
    {
        private static readonly TimeSpan Duree = TimeSpan.FromMinutes(5);
        private const int EssaisMaximum = 3;

        private readonly IMemoryCache _cache;
        private readonly IWebHostEnvironment _environnement;
        private readonly object _verrou = new();

        public OtpSimuleService(IMemoryCache cache, IWebHostEnvironment environnement)
        {
            _cache = cache;
            _environnement = environnement;
        }

        public Task<string?> EnvoyerAsync(string cle, string telephone)
        {
            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            _cache.Set("otp-" + cle, new CodeEnvoye(code), Duree);
            return Task.FromResult(_environnement.IsDevelopment() ? code : null);
        }

        public ResultatOtp Verifier(string cle, string code)
        {
            lock (_verrou)
            {
                if (!_cache.TryGetValue("otp-" + cle, out CodeEnvoye? envoye) || envoye == null)
                {
                    return ResultatOtp.Expire;
                }
                if (envoye.Essais >= EssaisMaximum)
                {
                    return ResultatOtp.Bloque;
                }

                envoye.Essais++;
                if (CryptographicOperations.FixedTimeEquals(
                        Encoding.UTF8.GetBytes(code), Encoding.UTF8.GetBytes(envoye.Code)))
                {
                    _cache.Remove("otp-" + cle); // un code ne sert qu'une fois
                    return ResultatOtp.Valide;
                }
                return envoye.Essais >= EssaisMaximum ? ResultatOtp.Bloque : ResultatOtp.Incorrect;
            }
        }

        private sealed class CodeEnvoye(string code)
        {
            public string Code { get; } = code;
            public int Essais { get; set; }
        }
    }
}
