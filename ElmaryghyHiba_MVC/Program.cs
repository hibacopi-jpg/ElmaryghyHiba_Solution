using Microsoft.AspNetCore.DataProtection;
using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Entities;
using ElmaryghyHiba_MVC.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------
builder.Services.AddControllersWithViews(options =>
{
    // Messages de saisie en français
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Ce champ est obligatoire.");
    messages.SetValueMustBeANumberAccessor(_ => "Saisissez un nombre.");
    messages.SetAttemptedValueIsInvalidAccessor((valeur, _) => $"La valeur « {valeur} » est invalide.");
    messages.SetValueIsInvalidAccessor(valeur => $"La valeur « {valeur} » est invalide.");
});

builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GymManagerConnection")));

// Identity : comptes, mots de passe hachés et rôles
builder.Services.AddIdentity<Utilisateur, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<GymDbContext>()
    .AddErrorDescriber<ErreursIdentityFrancais>()
    .AddDefaultTokenProviders();

// Les clés de chiffrement sont gardées dans la base : les QR Codes restent lisibles après un redémarrage
var protection = builder.Services.AddDataProtection()
    .SetApplicationName("GymManager")
    .PersistKeysToDbContext<GymDbContext>();
if (OperatingSystem.IsWindows())
{
    protection.ProtectKeysWithDpapi(); // les clés elles-mêmes sont chiffrées par le compte Windows
}

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Connexion";
    options.AccessDeniedPath = "/Account/AccesRefuse";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

builder.Services.AddScoped<IParametresService, ParametresService>();
builder.Services.AddScoped<IAdherentService, AdherentService>();
builder.Services.AddScoped<ICatalogueService, CatalogueService>();
builder.Services.AddScoped<IAbonnementService, AbonnementService>();
builder.Services.AddScoped<IPaiementService, PaiementService>();
builder.Services.AddScoped<IQrCodeService, QrCodeService>();
builder.Services.AddScoped<IAccesService, AccesService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IActivationService, ActivationService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IOtpService, OtpSimuleService>(); // à remplacer pour de vrais SMS

var app = builder.Build();

// En développement : applique les migrations et ajoute les données de départ
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await DbInitializer.InitialiserAsync(scope.ServiceProvider);
    await DonneesDemo.AjouterAsync(scope.ServiceProvider);
}

// ---------- Pipeline HTTP ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRequestLocalization("fr-FR");
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
