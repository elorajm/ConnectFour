using ConnectFour;
using ConnectFour.Components;
using Microsoft.JSInterop;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------
// Configure services
// ------------------------------------------------------------
// Register Blazor components and enable interactive server mode.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Make the GameState class available to all components.
builder.Services.AddSingleton<GameState>();

var app = builder.Build();

// ------------------------------------------------------------
// Configure the HTTP pipeline
// ------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    // Generic error handler and HSTS for production security
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

// Serve static content and connect the root Razor component
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// ------------------------------------------------------------
// Run the app
// ------------------------------------------------------------
app.Run();
