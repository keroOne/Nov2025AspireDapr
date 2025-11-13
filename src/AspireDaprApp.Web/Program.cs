using AspireDaprApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Blazor Serverの追加
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// HTTPクライアントの追加（サービスディスカバリーを使用）
builder.Services.AddHttpClient<OrderApiClient>(client =>
{
    // BaseAddressは設定しない（サービスディスカバリーが解決する）
}).AddServiceDiscovery();

builder.Services.AddHttpClient<InventoryApiClient>(client =>
{
    // BaseAddressは設定しない（サービスディスカバリーが解決する）
}).AddServiceDiscovery();

var app = builder.Build();

app.MapDefaultEndpoints();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
