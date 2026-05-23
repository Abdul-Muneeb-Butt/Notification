using Notification.Components;
using Notification_App.Services;

var builder = WebApplication.CreateBuilder(args);

// Register config and service as singletons
builder.Services.AddSingleton<NotificationConfig>();
builder.Services.AddSingleton<NotificationService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();