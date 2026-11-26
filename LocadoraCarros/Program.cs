using LocadoraCarros;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var aplicativo = builder.Build();

// coloca os veiculos de exemplo na lista (a frota fica na memoria enquanto o programa estiver rodando)
Locadora.CarregarExemplos();

aplicativo.UseStaticFiles();
aplicativo.UseRouting();

aplicativo.MapControllerRoute(
    name: "default",
    pattern: "{controller=Veiculos}/{action=Index}/{id?}");

aplicativo.Run();
