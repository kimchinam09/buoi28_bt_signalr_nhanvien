using buoi28_bt_signalr_nhanvien.Hubs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace buoi28_bt_signalr_nhanvien.Components;

// Khung dùng chung cho các trang CRUD nhân viên: mỗi trang 1 HubConnection,
// mở ở OnAfterRenderAsync(firstRender) (không mở lúc prerender) và đóng ở DisposeAsync.
public abstract class NhanVienHubPage : ComponentBase, IAsyncDisposable
{
    [Inject] protected NavigationManager Nav { get; set; } = default!;

    protected HubConnection? Hub { get; private set; }
    protected int SoNguoiOnline { get; private set; }
    protected bool DangKetNoiLai { get; private set; }
    protected string? Loi { get; private set; }

    // Trang con đăng ký các sự kiện cần nghe (chạy trước StartAsync để không lỡ sự kiện đầu tiên)
    protected virtual void DangKySuKien() { }

    // Trang con tải dữ liệu ban đầu; gọi lại sau khi tự kết nối lại để không bị dữ liệu cũ
    protected virtual Task SauKhiKetNoi() => Task.CompletedTask;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;

        Hub = new HubConnectionBuilder()
            .WithUrl(Nav.ToAbsoluteUri("/nhanvien-hub"))
            .WithAutomaticReconnect()
            .Build();

        Hub.Reconnecting += _ => InvokeAsync(() => { DangKetNoiLai = true; StateHasChanged(); });
        Hub.Reconnected += async _ =>
        {
            await InvokeAsync(() => { DangKetNoiLai = false; StateHasChanged(); });
            await SauKhiKetNoi();
        };

        Nghe<int>(NhanVienEvents.OnlineCount, n => SoNguoiOnline = n);
        DangKySuKien();

        await Hub.StartAsync();
        await SauKhiKetNoi();
    }

    // Handler On<T> chạy ngoài luồng render: cập nhật state và vẽ lại trong InvokeAsync
    protected void Nghe<T>(string suKien, Action<T> xuLy) =>
        Hub!.On<T>(suKien, data => InvokeAsync(() => { xuLy(data); StateHasChanged(); }));

    protected void Nghe<T1, T2>(string suKien, Action<T1, T2> xuLy) =>
        Hub!.On<T1, T2>(suKien, (a, b) => InvokeAsync(() => { xuLy(a, b); StateHasChanged(); }));

    // Gọi method ghi của Hub (thêm/sửa/xoá); Hub trả về thông báo lỗi, null = thành công
    protected async Task<bool> GoiLenh(string method, object arg)
    {
        Loi = Hub?.State == HubConnectionState.Connected
            ? await Hub.InvokeAsync<string?>(method, arg)
            : "Chưa kết nối được tới Hub";
        return Loi is null;
    }

    public async ValueTask DisposeAsync()
    {
        if (Hub is not null) await Hub.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
