using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using ReizenData.Repositories;
using ReizenServices;

var builder = WebApplication.CreateBuilder(args);

// Instellen Database
builder.Services.AddDbContext<ReizenDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("ReizenConnection"),
            x => x.MigrationsAssembly("ReizenData")));
// Toevoegen Services uit ReizenServices
builder.Services.AddTransient<WerelddeelService>();
builder.Services.AddTransient<LandService>();
builder.Services.AddTransient<BestemmingService>();
builder.Services.AddTransient<ReisService>();
builder.Services.AddTransient<KlantService>();
builder.Services.AddTransient<BoekingService>();
// Toevoegen Intefaces uit ReizenData
builder.Services.AddTransient<IWerelddeelRepository, SQLWerelddeelRepository>();
builder.Services.AddTransient<ILandRepository, SQLLandRepository>();
builder.Services.AddTransient<IBestemmingRepository, SQLBestemmingRepository>();
builder.Services.AddTransient<IReisRepository, SQLReisRepository>();
builder.Services.AddTransient<IKlantRepository, SQLKlantRepository>();
builder.Services.AddTransient<IBoekingRepository, SQLBoekingRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
