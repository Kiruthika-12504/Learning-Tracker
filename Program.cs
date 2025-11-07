using BlazorApp3;
using BlazorApp3.Services;
using BlazorApp3.Components;
using BlazorApp3.Controllers;


var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); // ✅ Use this for interactive server-side rendering

builder.Services.AddSingleton<UserService>();
builder.Services.AddHttpClient();
builder.Services.AddControllers();
builder.Services.AddCors();
builder.Services.AddSingleton<LearningService>();
builder.Services.AddScoped<UserSessionService>();
builder.Services.AddHttpClient("LocalApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5260/"); 
});
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("LocalApi"));

var app = builder.Build();
app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod());

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();
app.MapControllers();

app.MapRazorComponents<BlazorApp3.Components.App>() // ✅ Fully qualified path
// ✅ Fully qualify the App component
    .AddInteractiveServerRenderMode();    // ✅ Important for Web App interactivity

app.Run();
