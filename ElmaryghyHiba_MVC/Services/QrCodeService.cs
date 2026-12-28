using System.Security.Cryptography;
using System.Text;
using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using QRCoder;

namespace ElmaryghyHiba_MVC.Services
{
    public class QrCodeService : IQrCodeService
    {
        private readonly GymDbContext _context;
        private readonly IDataProtector _protecteur;
        private readonly ILogger<QrCodeService> _logger;

        public QrCodeService(GymDbContext context, IDataProtectionProvider protection, ILogger<QrCodeService> logger)
        {
            _context = context;
            _protecteur = protection.CreateProtector("GymManager.QrPersonnel");
            _logger = logger;
        }

        public string GenererJeton() => WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

        public string GenererCode()
        {
            // 28 caractères parmi 32 (sans 0, 1, I ni O, faciles à confondre) : 28 x 5 = 140 bits de hasard
            var hasard = RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ23456789", 28);
            return "Z7-" + string.Join('-', hasard.Chunk(7).Select(groupe => new string(groupe)));
        }

        public string NormaliserCode(string? code) =>
            new string((code ?? "").Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();

        public string Hacher(string jeton) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(jeton)));

        public string GenererImage(string contenu)
        {
            using var donnees = QRCodeGenerator.GenerateQrCode(contenu, QRCodeGenerator.ECCLevel.M);
            var png = new PngByteQRCode(donnees).GetGraphic(12, [0x11, 0x11, 0x11], [0xFF, 0xFF, 0xFF]);
            return "data:image/png;base64," + Convert.ToBase64String(png);
        }

        public async Task CreerQrPersonnelAsync(int adherentId)
        {
            await MarquerRevoquesAsync(adherentId);

            var jeton = GenererCode();
            _context.QrCodes.Add(new QrCodePersonnel
            {
                AdherentId = adherentId,
                // Le hash sert au contrôle ; la version chiffrée sert à réafficher le QR à son propriétaire
                JetonHash = Hacher(jeton),
                JetonChiffre = _protecteur.Protect(jeton),
                DateCreation = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

        public async Task RevoquerAsync(int adherentId)
        {
            await MarquerRevoquesAsync(adherentId);
            await _context.SaveChangesAsync();
        }

        public async Task<string?> LireCodePersonnelAsync(int adherentId)
        {
            var qr = await _context.QrCodes.AsNoTracking()
                .Where(q => q.AdherentId == adherentId && !q.EstRevoque)
                .OrderByDescending(q => q.Id)
                .FirstOrDefaultAsync();
            if (qr == null)
            {
                return null;
            }

            try
            {
                return _protecteur.Unprotect(qr.JetonChiffre);
            }
            catch (CryptographicException ex)
            {
                // Arrive si la base est déplacée sur un autre ordinateur : il faut régénérer le QR
                _logger.LogWarning(ex, "QR personnel {Id} illisible sur cet ordinateur.", qr.Id);
                return null;
            }
        }

        private async Task MarquerRevoquesAsync(int adherentId)
        {
            foreach (var qr in await _context.QrCodes
                         .Where(q => q.AdherentId == adherentId && !q.EstRevoque).ToListAsync())
            {
                qr.EstRevoque = true;
            }
        }
    }
}
