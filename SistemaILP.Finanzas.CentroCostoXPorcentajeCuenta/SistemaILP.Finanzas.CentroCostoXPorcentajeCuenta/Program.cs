using Microsoft.AspNetCore.Mvc.ApplicationParts;
using SistemaILP.Finanzas.CentroCostoXPorcentajeCuenta.Components;
using SistemaILP.UI.Core;
using SistemaILP.UI.Core.Controllers;
using SistemaILP.UI.Core.Pages;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpContextAccessor();
builder.Services.AddUICore();
builder.Services.AddControllers()
    .PartManager.ApplicationParts.Add(new AssemblyPart(typeof(AuthController).Assembly));

//builder.Services.AddScoped<ICentroCostoPctService, CentroCostoPctService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAntiforgery();

app.MapControllers();

app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(typeof(Login).Assembly)
    .AddInteractiveServerRenderMode();

app.Run();
