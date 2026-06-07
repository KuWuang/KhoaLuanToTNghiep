namespace WebsiteSinhDeTuDong.ViewModels
{
    public class ThongKeBaoCaoViewModel
    {
        public int TongSinhVien { get; set; }
        public int TongGiangVien { get; set; }
        public int TongMonHoc { get; set; }
        public int TongDeThi { get; set; }
        public int DeThiDangMo { get; set; }
        public int TongCauHoi { get; set; }
        public int TongLuotThi { get; set; }
        public int BaiDaNop { get; set; }
        public int BaiDangLam { get; set; }
        public double DiemTrungBinh { get; set; }
        public double TyLeDat { get; set; }
        public double TyLeHoanThanh { get; set; }
        public List<ThongKeTheoNgayItem> ThongKeTheoNgay { get; set; } = new();
        public List<ThongKeTheoMonHocItem> ThongKeTheoMonHoc { get; set; } = new();
        public List<ThongKeTheoDeThiItem> TopDeThi { get; set; } = new();
        public List<HoatDongThiGanDayItem> HoatDongGanDay { get; set; } = new();
    }

    public class ThongKeTheoNgayItem
    {
        public string Ngay { get; set; } = "";
        public int SoLuotThi { get; set; }
        public double DiemTrungBinh { get; set; }
    }

    public class ThongKeTheoMonHocItem
    {
        public string TenMonHoc { get; set; } = "";
        public string MaMonHoc { get; set; } = "";
        public int SoSinhVien { get; set; }
        public int SoDeThi { get; set; }
        public int SoCauHoi { get; set; }
        public int TongLuotThi { get; set; }
        public double DiemTrungBinh { get; set; }
        public double TyLeDat { get; set; }
    }

    public class ThongKeTheoDeThiItem
    {
        public string TenDeThi { get; set; } = "";
        public string TenMonHoc { get; set; } = "";
        public int LuotThi { get; set; }
        public double DiemTrungBinh { get; set; }
        public double TyLeDat { get; set; }
    }

    public class HoatDongThiGanDayItem
    {
        public string SinhVien { get; set; } = "";
        public string DeThi { get; set; } = "";
        public string MonHoc { get; set; } = "";
        public double? DiemSo { get; set; }
        public int SoCauDung { get; set; }
        public int SoCau { get; set; }
        public DateTime ThoiGian { get; set; }
        public string TrangThai { get; set; } = "";
    }
}
