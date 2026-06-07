using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSinhDeTuDong.Data;
using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Controllers
{
    public class SinhVienController : Controller
    {
        private readonly AppDbContext _db;

        public SinhVienController(AppDbContext db)
        {
            _db = db;
        }

        private IActionResult CheckLogin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role) || role != "sinhvien")
                return RedirectToAction("DangNhap", "Account");
            return null;
        }

        private NguoiDung GetCurrentUser()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            return _db.NguoiDung.FirstOrDefault(u => u.Email == email);
        }

        // ===== TRANG CHỦ / BẢNG SINH VIÊN =====
        public IActionResult BangSv()
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");  // ← THÊM

            // Thống kê bài thi của sinh viên
            var baiThiList = _db.BaiThi
                .Include(b => b.DeThi).ThenInclude(d => d.MonHoc)
                .Where(b => b.SinhVienId == user.Id)
                .OrderByDescending(b => b.ThoiGianBatDau)
                .ToList();

            ViewBag.TongBaiThi = baiThiList.Count;
            ViewBag.BaiDaHoanThanh = baiThiList.Count(b => b.TrangThai == "danop" || b.TrangThai == "cham_xong");
            ViewBag.DiemTrungBinh = baiThiList
                .Where(b => b.DiemSo.HasValue)
                .Select(b => b.DiemSo.Value)
                .DefaultIfEmpty(0)
                .Average();
            ViewBag.BaiThiGanDay = baiThiList.Take(5).ToList();

            // Đề thi đang hoạt động
            ViewBag.TongDeThi = _db.DeThi.Count(d => d.IsActive);

            return View();
        }

        public IActionResult NganHangCauHoi(string keyword = "", int? monHocId = null, string mucDo = "", int trang = 1)
        {
            var check = CheckLogin();
            if (check != null) return check;

            const int PAGE_SIZE = 50;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            ViewBag.DanhSachMonHoc = _db.MonHoc.AsNoTracking().OrderBy(m => m.TenMonHoc).ToList();
            ViewBag.Keyword = keyword;
            ViewBag.MonHocId = monHocId;
            ViewBag.MucDo = mucDo;
            ViewBag.Trang = trang;

            var query = _db.CauHoi
                .AsNoTracking()
                .Include(c => c.MonHoc)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(c => c.NoiDung.Contains(keyword));
            if (monHocId.HasValue)
                query = query.Where(c => c.MonHocId == monHocId.Value);
            if (!string.IsNullOrEmpty(mucDo))
                query = query.Where(c => c.MucDo == mucDo);

            int tongSo = query.Count();
            int tongTrang = (int)Math.Ceiling(tongSo / (double)PAGE_SIZE);

            ViewBag.TongSo = tongSo;
            ViewBag.TongTrang = tongTrang;
            ViewBag.PageSize = PAGE_SIZE;

            var danhSach = query
                .OrderByDescending(c => c.NgayTao)
                .Skip((trang - 1) * PAGE_SIZE)
                .Take(PAGE_SIZE)
                .ToList();

            return View("NganHangCauHoi_SV", danhSach);
        }

        // ===== KỲ THI (DANH SÁCH ĐỀ THI CÓ THỂ THI) =====
        public IActionResult KyThi(string keyword = "", int? monHocId = null)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");  // ← THÊM
            ViewBag.DanhSachMonHoc = _db.MonHoc.OrderBy(m => m.TenMonHoc).ToList();
            ViewBag.Keyword = keyword;
            ViewBag.MonHocId = monHocId;

            var query = _db.DeThi
                .Include(d => d.MonHoc)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(d => d.TenDeThi.Contains(keyword));
            if (monHocId.HasValue)
                query = query.Where(d => d.MonHocId == monHocId.Value);

            var danhSach = query.OrderByDescending(d => d.CreatedAt).ToList();

            // Lấy thông tin bài thi đã làm của sinh viên này
            var daDungDeThiIds = _db.BaiThi
                .Where(b => b.SinhVienId == user.Id && (b.TrangThai == "danop" || b.TrangThai == "cham_xong"))
                .Select(b => b.DeThiId)
                .ToHashSet();

            ViewBag.DaDungDeThiIds = daDungDeThiIds;

            var baiDangLam = _db.BaiThi
                .Include(b => b.DeThi).ThenInclude(d => d.MonHoc)
                .Where(b => b.SinhVienId == user.Id && b.TrangThai == "danglamthi" && b.DeThi.IsActive)
                .ToList();
            ViewBag.BaiDangLam = baiDangLam;

            return View(danhSach);
        }

        // ===== BÀI TẬP (CÁC BÀI ĐANG LÀM DỞ HOẶC CÓ THỂ LUYỆN TẬP) =====
        public IActionResult BaiTap(string keyword = "", int? monHocId = null)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");  // ← THÊM
            ViewBag.DanhSachMonHoc = _db.MonHoc.OrderBy(m => m.TenMonHoc).ToList();
            ViewBag.Keyword = keyword;
            ViewBag.MonHocId = monHocId;

            // Đề thi cho phép luyện tập (tất cả đề thi active)
            var query = _db.DeThi
                .Include(d => d.MonHoc)
                .Where(d => d.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(d => d.TenDeThi.Contains(keyword));
            if (monHocId.HasValue)
                query = query.Where(d => d.MonHocId == monHocId.Value);

            var danhSach = query.OrderByDescending(d => d.CreatedAt).ToList();

            // Bài đang làm dở
            var baiDangLam = _db.BaiThi
                .Include(b => b.DeThi).ThenInclude(d => d.MonHoc)
                .Where(b => b.SinhVienId == user.Id && b.TrangThai == "danglamthi")
                .ToList();

            ViewBag.BaiDangLam = baiDangLam;
            return View(danhSach);
        }

        // ===== KẾT QUẢ =====
        public IActionResult KetQua(int? monHocId = null)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");  // ← THÊM
            ViewBag.DanhSachMonHoc = _db.MonHoc.OrderBy(m => m.TenMonHoc).ToList();
            ViewBag.MonHocId = monHocId;

            var query = _db.BaiThi
                .Include(b => b.DeThi).ThenInclude(d => d.MonHoc)
                .Where(b => b.SinhVienId == user.Id && (b.TrangThai == "danop" || b.TrangThai == "cham_xong"))
                .AsQueryable();

            if (monHocId.HasValue)
                query = query.Where(b => b.DeThi.MonHocId == monHocId.Value);

            var danhSach = query.OrderByDescending(b => b.ThoiGianNop).ToList();

            // Thống kê
            ViewBag.TongBaiThi = danhSach.Count;
            ViewBag.DiemTrungBinh = danhSach.Where(b => b.DiemSo.HasValue).Select(b => b.DiemSo.Value).DefaultIfEmpty(0).Average();
            ViewBag.DiemCao = danhSach.Where(b => b.DiemSo.HasValue).Select(b => b.DiemSo.Value).DefaultIfEmpty(0).Max();
            ViewBag.DiemThap = danhSach.Where(b => b.DiemSo.HasValue).Select(b => b.DiemSo.Value).DefaultIfEmpty(0).Min();

            return View(danhSach);
        }

        // ===== CHI TIẾT KẾT QUẢ =====
        public IActionResult ChiTietKetQua()
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

            var baiThiId = HttpContext.Session.GetInt32("KetQuaHienTai");
            if (baiThiId == null)
                return RedirectToAction("KetQua");

            var baiThi = _db.BaiThi
                .Include(b => b.DeThi).ThenInclude(d => d.MonHoc)
                .Include(b => b.SinhVien)
                .FirstOrDefault(b => b.Id == baiThiId && b.SinhVienId == user.Id);

            if (baiThi == null) return RedirectToAction("KetQua");

            var chiTiet = _db.ChiTietBaiThi
                .Include(c => c.CauHoi)
                .Where(c => c.BaiThiId == baiThiId)
                .ToList();

            ViewBag.ChiTiet = chiTiet;
            return View(baiThi);
        }

        // ===== VÀO THI =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VaoThi(int deThiId)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            var deThi = _db.DeThi.Include(d => d.MonHoc).FirstOrDefault(d => d.Id == deThiId);
            if (deThi == null) return RedirectToAction("KyThi");

            if (!deThi.IsActive)
            {
                TempData["Error"] = "Kỳ thi này chưa sẵn sàng, vui lòng thử lại sau!";
                return RedirectToAction("KyThi");
            }

            // Kiểm tra bài thi đang làm dở — chỉ tiếp tục nếu đúng đề này
            var baiDangLam = _db.BaiThi.FirstOrDefault(b =>
                b.SinhVienId == user.Id && b.DeThiId == deThiId && b.TrangThai == "danglamthi");

            if (baiDangLam != null)
            {
                HttpContext.Session.SetInt32("BaiThiHienTai", baiDangLam.Id);
                return RedirectToAction("PhongThi");
            }

            

            // Lấy câu hỏi ngẫu nhiên từ ngân hàng của đề thi
            var cauHoiDeThis = _db.DeThiCauHoi
                .Where(dc => dc.DeThiId == deThiId)
                .Select(dc => dc.CauHoiId)
                .ToList();

            List<int> selectedIds;
            if (cauHoiDeThis.Count >= deThi.SoCau)
            {
                selectedIds = cauHoiDeThis.OrderBy(_ => Guid.NewGuid()).Take(deThi.SoCau).ToList();
            }
            else
            {
                TempData["Error"] = $"Đề thi chỉ có {cauHoiDeThis.Count}/{deThi.SoCau} câu hỏi. Vui lòng liên hệ giảng viên!";
                return RedirectToAction("KyThi");
            }
            // Tạo bài thi mới
            var baiThi = new BaiThi
            {
                SinhVienId = user.Id,
                DeThiId = deThiId,
                ThoiGianBatDau = DateTime.Now,
                TrangThai = "danglamthi"
            };
            _db.BaiThi.Add(baiThi);
            _db.SaveChanges();

            // Tạo chi tiết bài thi (các câu hỏi)
            int thuTu = 1;
            foreach (var cauHoiId in selectedIds)
            {
                _db.ChiTietBaiThi.Add(new ChiTietBaiThi
                {
                    BaiThiId = baiThi.Id,
                    CauHoiId = cauHoiId,
                    TraLoi = null,
                    LaDung = null
                });
                thuTu++;
            }
            _db.SaveChanges();

            HttpContext.Session.SetInt32("BaiThiHienTai", baiThi.Id);
            return RedirectToAction("PhongThi");
        }

        // ===== PHÒNG THI =====
        public IActionResult PhongThi()
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

            var baiThiId = HttpContext.Session.GetInt32("BaiThiHienTai");
            if (baiThiId == null)
                return RedirectToAction("KyThi");

            var baiThi = _db.BaiThi
                .Include(b => b.DeThi).ThenInclude(d => d.MonHoc)
                .FirstOrDefault(b => b.Id == baiThiId && b.SinhVienId == user.Id);

            if (baiThi == null)
                return RedirectToAction("KyThi");

            // Kiểm tra hết giờ
            var elapsed = (DateTime.Now - baiThi.ThoiGianBatDau).TotalSeconds;
            var totalSeconds = baiThi.DeThi.ThoiGianPhut * 60;
            if (elapsed >= totalSeconds && baiThi.TrangThai == "danglamthi")
            {
                // Tự động nộp bài
                var chiTietList = _db.ChiTietBaiThi
                    .Include(c => c.CauHoi)
                    .Where(c => c.BaiThiId == baiThi.Id)
                    .ToList();

                int soCauDung = 0;
                foreach (var ct in chiTietList)
                {
                    string traLoiSV = (ct.TraLoi ?? "").Trim().ToUpper();
                    string dapAnDung = (ct.CauHoi?.DapAnDung ?? "").Trim().ToUpper();
                    ct.LaDung = !string.IsNullOrEmpty(traLoiSV) && traLoiSV == dapAnDung;
                    if (ct.LaDung == true) soCauDung++;
                }

                baiThi.SoCauDung = soCauDung;
                baiThi.DiemSo = chiTietList.Count > 0
                    ? Math.Round((double)soCauDung / chiTietList.Count * 10, 2)
                    : 0;
                baiThi.ThoiGianNop = DateTime.Now;
                baiThi.TrangThai = "danop";
                _db.SaveChanges();

                HttpContext.Session.SetInt32("KetQuaHienTai", baiThi.Id);
                TempData["HetGio"] = "Hết giờ làm bài! Bài thi đã được tự động nộp.";
                return RedirectToAction("ChiTietKetQua");
            }

            if (baiThi.TrangThai != "danglamthi")
                return RedirectToAction("KyThi");

            var chiTiet = _db.ChiTietBaiThi
                .Include(c => c.CauHoi)
                .Where(c => c.BaiThiId == baiThiId)
                .OrderBy(c => c.Id)
                .ToList();

            ViewBag.ChiTiet = chiTiet;

            ViewBag.ThoiGianConLai = Math.Max(0, (int)(totalSeconds - elapsed));

            return View(baiThi);
        }

        // ===== LƯU ĐÁP ÁN =====
        [HttpPost]
        [IgnoreAntiforgeryToken] // AJAX endpoint không cần CSRF token
        public IActionResult LuuDapAn(int baiThiId, int cauHoiId, string traLoi)
        {
            var check = CheckLogin();
            if (check != null) return Json(new { success = false });

            var chiTiet = _db.ChiTietBaiThi.FirstOrDefault(c =>
            c.BaiThiId == baiThiId && c.CauHoiId == cauHoiId)
            ?? _db.ChiTietBaiThi.FirstOrDefault(c => c.Id == cauHoiId);

            if (chiTiet != null)
            {
                // Chuẩn hóa luôn khi lưu: trim + uppercase
                chiTiet.TraLoi = string.IsNullOrEmpty(traLoi)
                    ? null
                    : traLoi.Trim().ToUpper();
                _db.SaveChanges();
            }

            return Json(new { success = true });
        }

        // ===== NỘP BÀI =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NopBai(int baiThiId)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            var baiThi = _db.BaiThi.FirstOrDefault(b => b.Id == baiThiId && b.SinhVienId == user.Id);
            if (baiThi == null) return RedirectToAction("KyThi");

            // Chấm điểm
            var chiTietList = _db.ChiTietBaiThi
                .Include(c => c.CauHoi)
                .Where(c => c.BaiThiId == baiThiId)
                .ToList();

            int soCauDung = 0;
            foreach (var ct in chiTietList)
            {
                // Chuẩn hóa cả 2 vế trước khi so sánh
                string traLoiSV = (ct.TraLoi ?? "").Trim().ToUpper();
                string dapAnDung = (ct.CauHoi?.DapAnDung ?? "").Trim().ToUpper();
                ct.LaDung = !string.IsNullOrEmpty(traLoiSV) && traLoiSV == dapAnDung;
                if (ct.LaDung == true) soCauDung++;
            }

            baiThi.SoCauDung = soCauDung;
            baiThi.DiemSo = chiTietList.Count > 0
                ? Math.Round((double)soCauDung / chiTietList.Count * 10, 2)
                : 0;
            baiThi.ThoiGianNop = DateTime.Now;
            baiThi.TrangThai = "danop";

            _db.SaveChanges();

            HttpContext.Session.SetInt32("KetQuaHienTai", baiThiId);
            TempData["NopBaiSuccess"] = "Nộp bài thành công!";
            return RedirectToAction("ChiTietKetQua");
        }

        // ===== NỘP BÀI VỚI ĐÁP ÁN TỪ FORM (FIX) =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NopBaiVoiDapAn(int baiThiId, IFormCollection form)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            var baiThi = _db.BaiThi.FirstOrDefault(b =>
                b.Id == baiThiId && b.SinhVienId == user.Id);
            if (baiThi == null) return RedirectToAction("KyThi");

            var chiTietList = _db.ChiTietBaiThi
                .Include(c => c.CauHoi)
                .Where(c => c.BaiThiId == baiThiId)
                .ToList();

            int soCauDung = 0;
            foreach (var ct in chiTietList)
            {
                // ✅ Đọc đáp án từ form radio: tên field là "traLoi_{CauHoiId}"
                string traLoi = form[$"traLoi_{ct.Id}"].ToString().Trim().ToUpper();
                string dapAnDung = (ct.CauHoi?.DapAnDung ?? "").Trim().ToUpper();

                ct.TraLoi = string.IsNullOrEmpty(traLoi) ? null : traLoi;
                ct.LaDung = !string.IsNullOrEmpty(traLoi) && traLoi == dapAnDung;
                if (ct.LaDung == true) soCauDung++;
            }

            baiThi.SoCauDung = soCauDung;
            baiThi.DiemSo = chiTietList.Count > 0
                ? Math.Round((double)soCauDung / chiTietList.Count * 10, 2)
                : 0;
            baiThi.ThoiGianNop = DateTime.Now;
            baiThi.TrangThai = "danop";

            _db.SaveChanges();

            HttpContext.Session.SetInt32("KetQuaHienTai", baiThiId);
            TempData["NopBaiSuccess"] = "Nộp bài thành công!";
            return RedirectToAction("ChiTietKetQua");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TiepTucThi(int baiThiId)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            var baiThi = _db.BaiThi.FirstOrDefault(b =>
                b.Id == baiThiId && b.SinhVienId == user.Id && b.TrangThai == "danglamthi");

            if (baiThi == null) return RedirectToAction("KyThi");

            HttpContext.Session.SetInt32("BaiThiHienTai", baiThi.Id);
            return RedirectToAction("PhongThi");
        }
        // ===== XEM CHI TIẾT KẾT QUẢ TỪ DANH SÁCH =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XemChiTiet(int baiThiId)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var user = GetCurrentUser();
            var baiThi = _db.BaiThi.FirstOrDefault(b =>
                b.Id == baiThiId && b.SinhVienId == user.Id);

            if (baiThi == null) return RedirectToAction("KetQua");

            HttpContext.Session.SetInt32("KetQuaHienTai", baiThiId);
            return RedirectToAction("ChiTietKetQua");
        }
        // ===== HỖ TRỢ =====
        public IActionResult HoTro()
        {
            var check = CheckLogin();
            if (check != null) return check;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");  // ← THÊM
            return View();
        }
    }
}
