using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using NameScramble.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register application services
builder.Services.AddSingleton<ValidationService>();
builder.Services.AddSingleton<IWordDictionaryService, WordDictionaryService>();
builder.Services.AddScoped<WordGenerationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<NameScramble.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
