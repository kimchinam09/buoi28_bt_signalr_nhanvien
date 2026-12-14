using buoi28_bt_signalr_nhanvien.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Blazor Server (Razor Pages host + circuit)
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// HttpClient để NhanVienHub gọi QuanLyNhanVienApi
builder.Services.AddHttpClient(NhanVienHub.ApiClientName, client =>
{
    client.BaseAddress = new Uri("https://svcy.myclass.vn/api/");
});
builder.Services.AddSignalR();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapHub<NhanVienHub>("/nhanvien-hub");
app.MapFallbackToPage("/_Host");

app.Run();
