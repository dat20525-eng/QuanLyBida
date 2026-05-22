using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace Đồ_án_Wed
{
    [Serializable]
    public class TaiKhoan
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }

    [Serializable]
    public class NhanVien
    {
        public int MaNV { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string ChucVu { get; set; }
        public double LuongCoBan { get; set; }
        public int SoCa { get; set; }
        public double Thuong { get; set; }
        public double Phat { get; set; }
        public double TongLuong { get { return LuongCoBan + (SoCa * 120000) + Thuong - Phat; } set { } }
    }

    [Serializable]
    public class BanBida
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string TrangThai { get; set; }
        public double GiaTheoGio { get; set; }
    }

    [Serializable]
    public class DatBan
    {
        public int Id { get; set; }
        public int MaBan { get; set; }
        public string TenKhach { get; set; }
        public string SDT { get; set; }
        public DateTime GioBatDau { get; set; }
    }

    [Serializable]
    public class HoaDon
    {
        public int MaHD { get; set; }
        public int MaBan { get; set; }
        public string TenKhach { get; set; }
        public DateTime GioVao { get; set; }
        public DateTime GioRa { get; set; }
        public double TienBan { get; set; }
        public double TienDichVu { get; set; }
        public double TongTien { get; set; }
    }

    [Serializable]
    public class MonAnTam
    {
        public int MaBan { get; set; }
        public string TenMon { get; set; }
        public double Gia { get; set; }
        public int SoLuong { get; set; }
        public double ThanhTien { get { return Gia * SoLuong; } set { } }
    }

    [Serializable]
    public class QuanLyBidaData
    {
        public List<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();
        public List<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
        public List<BanBida> BanBidas { get; set; } = new List<BanBida>();
        public List<DatBan> DatBans { get; set; } = new List<DatBan>();
        public List<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
        public List<MonAnTam> MonAnTams { get; set; } = new List<MonAnTam>();
    }

    public static class AppState
    {
        public static string CurrentUser = "";
        public static string CurrentRole = "";
        public static int CurrentTableId = 1;
    }

    public static class LocalDatabase
    {
        private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QuanLyBidaWinForms");
        private static readonly string FilePath = Path.Combine(Folder, "data.xml");

        public static QuanLyBidaData Data { get; private set; }

        public static void Load()
        {
            Directory.CreateDirectory(Folder);
            if (File.Exists(FilePath))
            {
                using (var fs = File.OpenRead(FilePath))
                {
                    Data = (QuanLyBidaData)new XmlSerializer(typeof(QuanLyBidaData)).Deserialize(fs);
                }
                EnsureData();
            }
            else
            {
                Data = new QuanLyBidaData();
                Seed();
                Save();
            }
        }

        public static void Save()
        {
            Directory.CreateDirectory(Folder);
            using (var fs = File.Create(FilePath))
            {
                new XmlSerializer(typeof(QuanLyBidaData)).Serialize(fs, Data);
            }
        }

        public static void ResetSampleData()
        {
            Data = new QuanLyBidaData();
            Seed();
            Save();
        }

        private static void EnsureData()
        {
            if (Data == null) Data = new QuanLyBidaData();
            if (Data.TaiKhoans == null) Data.TaiKhoans = new List<TaiKhoan>();
            if (Data.NhanViens == null) Data.NhanViens = new List<NhanVien>();
            if (Data.BanBidas == null) Data.BanBidas = new List<BanBida>();
            if (Data.DatBans == null) Data.DatBans = new List<DatBan>();
            if (Data.HoaDons == null) Data.HoaDons = new List<HoaDon>();
            if (Data.MonAnTams == null) Data.MonAnTams = new List<MonAnTam>();
            if (!Data.TaiKhoans.Any(x => x.Username.Equals("admin", StringComparison.OrdinalIgnoreCase)))
                Data.TaiKhoans.Add(new TaiKhoan { Id = NextAccountIdSafe(), Username = "admin", Password = "123", Role = "Admin" });
            if (!Data.TaiKhoans.Any(x => x.Username.Equals("nhanvien", StringComparison.OrdinalIgnoreCase)))
                Data.TaiKhoans.Add(new TaiKhoan { Id = NextAccountIdSafe(), Username = "nhanvien", Password = "123", Role = "NhanVien" });
            if (Data.NhanViens.Count == 0)
            {
                Data.NhanViens.Add(new NhanVien { MaNV = 1, HoTen = "Nguyễn Văn An", SDT = "0901000001", ChucVu = "Quản lý", LuongCoBan = 6500000, SoCa = 26, Thuong = 500000, Phat = 0 });
                Data.NhanViens.Add(new NhanVien { MaNV = 2, HoTen = "Trần Minh Bình", SDT = "0901000002", ChucVu = "Nhân viên", LuongCoBan = 4200000, SoCa = 24, Thuong = 200000, Phat = 0 });
            }
            Save();
        }

        private static int NextAccountIdSafe()
        {
            return Data == null || Data.TaiKhoans == null || Data.TaiKhoans.Count == 0 ? 1 : Data.TaiKhoans.Max(x => x.Id) + 1;
        }

        private static void Seed()
        {
            Data.TaiKhoans.Add(new TaiKhoan { Id = 1, Username = "admin", Password = "123", Role = "Admin" });
            Data.TaiKhoans.Add(new TaiKhoan { Id = 2, Username = "nhanvien", Password = "123", Role = "NhanVien" });
            Data.NhanViens.Add(new NhanVien { MaNV = 1, HoTen = "Nguyễn Văn An", SDT = "0901000001", ChucVu = "Quản lý", LuongCoBan = 6500000, SoCa = 26, Thuong = 500000, Phat = 0 });
            Data.NhanViens.Add(new NhanVien { MaNV = 2, HoTen = "Trần Minh Bình", SDT = "0901000002", ChucVu = "Nhân viên", LuongCoBan = 4200000, SoCa = 24, Thuong = 200000, Phat = 0 });

            for (int i = 1; i <= 10; i++)
            {
                Data.BanBidas.Add(new BanBida
                {
                    MaBan = i,
                    TenBan = "Bàn " + i,
                    TrangThai = "Trống",
                    GiaTheoGio = 50000
                });
            }
        }

        public static int NextAccountId()
        {
            return Data.TaiKhoans.Count == 0 ? 1 : Data.TaiKhoans.Max(x => x.Id) + 1;
        }

        public static int NextNhanVienId()
        {
            return Data.NhanViens.Count == 0 ? 1 : Data.NhanViens.Max(x => x.MaNV) + 1;
        }

        public static int NextDatBanId()
        {
            return Data.DatBans.Count == 0 ? 1 : Data.DatBans.Max(x => x.Id) + 1;
        }

        public static int NextHoaDonId()
        {
            return Data.HoaDons.Count == 0 ? 1 : Data.HoaDons.Max(x => x.MaHD) + 1;
        }
    }
}
