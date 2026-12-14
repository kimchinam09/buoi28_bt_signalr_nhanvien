using buoi28_bt_signalr_nhanvien.Models.DTO;
using Microsoft.AspNetCore.SignalR;

namespace buoi28_bt_signalr_nhanvien.Hubs;

// Hub chỉ gửi bằng Clients.All; mỗi trang tự lọc dữ liệu của mình.
// Các method ghi (thêm/sửa/xoá) trả về thông báo lỗi cho người gọi, null = thành công.
public class NhanVienHub : Hub
{
    public const string ApiClientName = "api-nhanvien";
    const string Api = "QuanLyNhanVienApi";

    static int _soNguoiOnline;

    readonly HttpClient _http;

    public NhanVienHub(IHttpClientFactory factory) => _http = factory.CreateClient(ApiClientName);

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
        await Clients.All.SendAsync(NhanVienEvents.OnlineCount, Interlocked.Increment(ref _soNguoiOnline));
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
        await Clients.All.SendAsync(NhanVienEvents.OnlineCount, Interlocked.Decrement(ref _soNguoiOnline));
    }

    public async Task GetAllNhanVien()
    {
        var ds = await _http.GetFromJsonAsync<NhanVienWSDTO[]>($"{Api}/LayDanhSachNhanVien");
        await Clients.All.SendAsync(NhanVienEvents.ReceiveAllNhanVien, ds ?? []);
    }

    public async Task GetNhanVienById(int ma)
    {
        // 200 → JSON nhân viên, 404 → chuỗi "Không tìm thấy..." nên phải kiểm tra trước khi đọc JSON
        var res = await _http.GetAsync($"{Api}/LayThongTinNhanVien?maNhanVien={ma}");
        if (res.IsSuccessStatusCode)
            await Clients.All.SendAsync(NhanVienEvents.ReceiveNhanVien, await res.Content.ReadFromJsonAsync<NhanVienWSDTO>());
        else
            await Clients.All.SendAsync(NhanVienEvents.NhanVienNotFound, ma);
    }

    public async Task<string?> InsertNhanVien(NhanVienWSDTO nv)
    {
        var tonTai = await _http.GetAsync($"{Api}/LayThongTinNhanVien?maNhanVien={nv.MaNhanVien}");
        if (tonTai.IsSuccessStatusCode)
            return $"Mã nhân viên {nv.MaNhanVien} đã tồn tại";

        var res = await _http.PostAsJsonAsync($"{Api}/ThemNhanVien", nv);
        if (!res.IsSuccessStatusCode) return LoiApi(res);

        await GetAllNhanVien();
        return null;
    }

    public async Task<string?> UpdateNhanVien(NhanVienWSDTO nv)
    {
        // Thành công trả 204 No Content: không có body để đọc
        var res = await _http.PutAsJsonAsync($"{Api}/CapNhatThongTinNhanVien?maNhanVien={nv.MaNhanVien}", nv);
        if (!res.IsSuccessStatusCode) return LoiApi(res);

        await GetNhanVienById(nv.MaNhanVien);
        await GetAllNhanVien();
        return null;
    }

    public async Task<string?> DeleteNhanVien(int ma)
    {
        // API xoá nhận tham số tên maSinhVien (không phải maNhanVien)
        var res = await _http.DeleteAsync($"{Api}/XoaNhanVien?maSinhVien={ma}");
        if (!res.IsSuccessStatusCode) return LoiApi(res);

        await Clients.All.SendAsync(NhanVienEvents.NhanVienDeleted, ma);
        await GetAllNhanVien();
        return null;
    }

    // Có tab đang gõ: gửi kèm ConnectionId để tab gửi biết mà bỏ qua
    public Task EditingNhanVien(NhanVienWSDTO nv) =>
        Clients.All.SendAsync(NhanVienEvents.ReceiveEditingNhanVien, Context.ConnectionId, nv);

    static string LoiApi(HttpResponseMessage res) => $"API lỗi: {(int)res.StatusCode} {res.ReasonPhrase}";
}
