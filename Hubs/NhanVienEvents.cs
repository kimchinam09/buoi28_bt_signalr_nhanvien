namespace buoi28_bt_signalr_nhanvien.Hubs;

// Tên sự kiện Hub gửi đi: dùng chung cho SendAsync (Hub) và On<T> (component) để không gõ sai
public static class NhanVienEvents
{
    public const string ReceiveAllNhanVien = nameof(ReceiveAllNhanVien);
    public const string ReceiveNhanVien = nameof(ReceiveNhanVien);
    public const string ReceiveEditingNhanVien = nameof(ReceiveEditingNhanVien);
    public const string NhanVienNotFound = nameof(NhanVienNotFound);
    public const string NhanVienDeleted = nameof(NhanVienDeleted);
    public const string OnlineCount = nameof(OnlineCount);
}
