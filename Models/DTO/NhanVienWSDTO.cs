using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace buoi28_bt_signalr_nhanvien.Models.DTO;

public class NhanVienWSDTO
{
    // Chức vụ → hệ số (tự điền khi chọn chức vụ)
    public static readonly Dictionary<string, int> HeSoTheoChucVu = new()
    {
        ["Sếp"] = 3,
        ["Trưởng phòng"] = 2,
        ["Nhân viên"] = 1,
    };

    [JsonPropertyName("maNhanVien")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã phải là số nguyên > 0")]
    public int MaNhanVien { get; set; }

    [JsonPropertyName("tenNhanVien")]
    [Required(ErrorMessage = "Tên không được để trống")]
    [RegularExpression(@"^[\p{L}\s]+$", ErrorMessage = "Tên chỉ chứa chữ và khoảng trắng")]
    public string TenNhanVien { get; set; } = "";

    [JsonPropertyName("chucVu")]
    [Required(ErrorMessage = "Chọn chức vụ")]
    public string ChucVu { get; set; } = "";

    [JsonPropertyName("heSoChucVu")]
    public int HeSoChucVu { get; set; }

    [JsonPropertyName("luongCoBan")]
    [Range(1_000_000d, 20_000_000d, ErrorMessage = "Lương cơ bản từ 1.000.000 đến 20.000.000")]
    public double LuongCoBan { get; set; }

    [JsonPropertyName("soGioLamTrongThang")]
    [Range(80d, 200d, ErrorMessage = "Giờ làm trong tháng từ 80 đến 200")]
    public double SoGioLamTrongThang { get; set; }
}
