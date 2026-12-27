using ElmaryghyHiba_MVC.Data;
using ElmaryghyHiba_MVC.Services;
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

builder.Services.AddScoped<IAdherentService, AdherentService>();

var app = builder.Build();

// ---------- Pipeline HTTP ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRequestLocalization("fr-FR");
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
