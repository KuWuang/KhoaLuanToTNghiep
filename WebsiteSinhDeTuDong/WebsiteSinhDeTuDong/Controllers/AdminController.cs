using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSinhDeTuDong.Data;
using WebsiteSinhDeTuDong.Models;
using WebsiteSinhDeTuDong.Services;
using WebsiteSinhDeTuDong.ViewModels;

namespace WebsiteSinhDeTuDong.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly ISubjectService _subjectService;
        private readonly IExamService _examService;
        private readonly AppDbContext _db;
        private readonly IEmailService _emailService;

        public AdminController(IUserService userService, ISubjectService subjectService,
                               IExamService examService, AppDbContext db, IEmailService emailService)
        {
            _userService = userService;
            _subjectService = subjectService;
            _examService = examService;
            _db = db;
            _emailService = emailService;
        }

        private IActionResult CheckAdminLogin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role) || role != "admin")
                return RedirectToAction("DangNhap", "Account");
            return null;
        }

        // ✅ Helper dùng chung — đếm tất cả chờ duyệt (trừ admin)
        private int SoTaiKhoanChoDuyet() =>
            _db.NguoiDung.Count(u => u.VaiTro != "admin" && u.TrangThaiDuyet == "cho_duyet");

        // ===== TỔNG QUAN =====
        public IActionResult BangAdmin()
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            var allUsers = _userService.GetAllUsers();
            ViewBag.TotalSinhVien = allUsers.Count(u => u.VaiTro == "sinhvien");
            ViewBag.TotalGiangVien = allUsers.Count(u => u.VaiTro == "giangvien");
            ViewBag.TotalUsers = allUsers.Count;
            ViewBag.TotalSubjects = _subjectService.GetAllSubjects().Count;
            ViewBag.TotalExams = _examService.GetAllExams().Count;
            ViewBag.ActiveExams = _examService.GetAllExams().Count(e => e.IsActive);

            ViewBag.HoatDongGanDay = _db.BaiThi
                .Include(b => b.SinhVien)
                .Include(b => b.DeThi).ThenInclude(d => d.MonHoc)
                .OrderByDescending(b => b.ThoiGianBatDau)
                .Take(10).ToList();

            ViewBag.SoChoDuyet = SoTaiKhoanChoDuyet();
            return View();
        }

        // ===== QUẢN LÝ NGƯỜI DÙNG =====
        public IActionResult QuanLyNguoiDung(string keyword = "", string role = "")
        {
            var check = CheckAdminLogin();
            if (check != null) return check;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            var users = (!string.IsNullOrEmpty(keyword) || !string.IsNullOrEmpty(role))
                ? _userService.SearchUsers(keyword, role)
                : _userService.GetAllUsers();

            ViewBag.SoChoDuyet = SoTaiKhoanChoDuyet();
            return View(users);
        }

        [HttpPost]
        public IActionResult ThemNguoiDung(string email, string password, string hoTen, string role)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            var validRoles = new[] { "admin", "giangvien", "sinhvien" };
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password) && validRoles.Contains(role))
            {
                _userService.AddUser(new NguoiDung
                {
                    Email = email,
                    MatKhau = password,
                    HoTen = hoTen,
                    VaiTro = role,
                    IsActive = true,
                    TrangThaiDuyet = "da_duyet"
                });
                TempData["Success"] = $"Đã thêm người dùng {hoTen} thành công!";
            }
            else
            {
                TempData["Error"] = "Thêm thất bại. Vui lòng kiểm tra lại thông tin.";
            }
            return RedirectToAction("QuanLyNguoiDung");
        }

        [HttpPost]
        public IActionResult SuaNguoiDung(int id, string email, string hoTen, string role, string password)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            var validRoles = new[] { "admin", "giangvien", "sinhvien" };
            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == id);
            if (user != null && validRoles.Contains(role))
            {
                user.Email = email; user.HoTen = hoTen; user.VaiTro = role;
                if (!string.IsNullOrEmpty(password))
                    user.MatKhau = password;
                _db.SaveChanges();
                TempData["Success"] = $"Đã cập nhật thông tin {hoTen} thành công!";
            }
            else
            {
                TempData["Error"] = "Cập nhật thất bại.";
            }
            return RedirectToAction("QuanLyNguoiDung");
        }

        [HttpPost]
        public IActionResult XoaNguoiDung(int id)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;
            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == id);
            string ten = user?.HoTen ?? "người dùng";
            _userService.DeleteUser(id);
            TempData["Success"] = $"Đã xóa tài khoản {ten} thành công!";
            return RedirectToAction("QuanLyNguoiDung");
        }
        // ===== QUẢN LÝ MÔN HỌC =====
        public IActionResult QuanLyMonHoc(string keyword = "")
        {
            var check = CheckAdminLogin();
            if (check != null) return check;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            var subjects = !string.IsNullOrEmpty(keyword)
                ? _subjectService.SearchSubjects(keyword)
                : _subjectService.GetAllSubjects();

            ViewBag.SoChoDuyet = SoTaiKhoanChoDuyet();
            return View(subjects);
        }

        [HttpPost]
        public IActionResult ThemMonHoc(string tenMonHoc, string maMonHoc, int soTinChi, string giangVien)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            if (!string.IsNullOrEmpty(tenMonHoc) && !string.IsNullOrEmpty(maMonHoc))
            {
                _subjectService.AddSubject(new MonHoc
                {
                    TenMonHoc = tenMonHoc,
                    MaMonHoc = maMonHoc,
                    SoTinChi = soTinChi,
                    GiangVien = giangVien
                });
            }
            return RedirectToAction("QuanLyMonHoc");
        }

        [HttpPost]
        public IActionResult SuaMonHoc(int id, string tenMonHoc, string maMonHoc, int soTinChi, string giangVien)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            var mon = _db.MonHoc.FirstOrDefault(m => m.Id == id);
            if (mon != null)
            {
                mon.TenMonHoc = tenMonHoc;
                mon.MaMonHoc = maMonHoc;
                mon.SoTinChi = soTinChi;
                mon.GiangVien = giangVien;
                _db.SaveChanges();
            }
            return RedirectToAction("QuanLyMonHoc");
        }

        [HttpPost]
        public IActionResult XoaMonHoc(int id)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;
            _subjectService.DeleteSubject(id);
            return RedirectToAction("QuanLyMonHoc");
        }

        // ===== QUẢN LÝ ĐỀ THI =====
        public IActionResult QuanLyDeThi(string keyword = "", int? monHocId = null)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.DanhSachMonHoc = _subjectService.GetAllSubjects();

            var exams = (!string.IsNullOrEmpty(keyword) || monHocId.HasValue)
                ? _examService.SearchExams(keyword, monHocId)
                : _examService.GetAllExams();

            ViewBag.SoChoDuyet = SoTaiKhoanChoDuyet();
            return View(exams);
        }

        [HttpPost]
        public IActionResult ThemDeThi(string tenDeThi, int monHocId, int soCau, int thoiGianPhut)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            if (!string.IsNullOrEmpty(tenDeThi))
            {
                _examService.AddExam(new DeThi
                {
                    TenDeThi = tenDeThi,
                    MonHocId = monHocId,
                    SoCau = soCau,
                    ThoiGianPhut = thoiGianPhut,
                    IsActive = true
                });
            }
            return RedirectToAction("QuanLyDeThi");
        }

        [HttpPost]
        public IActionResult SuaDeThi(int id, string tenDeThi, int monHocId, int soCau, int thoiGianPhut)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            var de = _db.DeThi.FirstOrDefault(d => d.Id == id);
            if (de != null)
            {
                de.TenDeThi = tenDeThi;
                de.MonHocId = monHocId;
                de.SoCau = soCau;
                de.ThoiGianPhut = thoiGianPhut;
                _db.SaveChanges();
            }
            return RedirectToAction("QuanLyDeThi");
        }

        [HttpPost]
        public IActionResult XoaDeThi(int id)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;
            _examService.DeleteExam(id);
            return RedirectToAction("QuanLyDeThi");
        }

        // ===== THỐNG KÊ =====
        public IActionResult ThongKeBaoCao()
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.SoChoDuyet = SoTaiKhoanChoDuyet();

            var users = _db.NguoiDung.AsNoTracking().ToList();
            var monHocs = _db.MonHoc.AsNoTracking().ToList();
            var deThis = _db.DeThi.AsNoTracking().Include(d => d.MonHoc).ToList();
            var cauHois = _db.CauHoi.AsNoTracking().ToList();
            var baiThis = _db.BaiThi
                .AsNoTracking()
                .Include(b => b.SinhVien)
                .Include(b => b.DeThi).ThenInclude(d => d.MonHoc)
                .ToList();

            var baiDaNop = baiThis
                .Where(b => b.DiemSo.HasValue || b.TrangThai == "danop" || b.TrangThai == "cham_xong")
                .ToList();

            double diemTrungBinh = baiDaNop.Any(b => b.DiemSo.HasValue)
                ? Math.Round(baiDaNop.Where(b => b.DiemSo.HasValue).Average(b => b.DiemSo!.Value), 1)
                : 0;

            double tyLeDat = baiDaNop.Any(b => b.DiemSo.HasValue)
                ? Math.Round(baiDaNop.Count(b => b.DiemSo.HasValue && b.DiemSo.Value >= 5) * 100.0 / baiDaNop.Count(b => b.DiemSo.HasValue), 1)
                : 0;

            var today = DateTime.Today;
            var thongKeTheoNgay = Enumerable.Range(0, 7)
                .Select(i => today.AddDays(-6 + i))
                .Select(day =>
                {
                    var items = baiDaNop.Where(b => (b.ThoiGianNop ?? b.ThoiGianBatDau).Date == day.Date).ToList();
                    return new ThongKeTheoNgayItem
                    {
                        Ngay = day.ToString("dd/MM"),
                        SoLuotThi = items.Count,
                        DiemTrungBinh = items.Any(b => b.DiemSo.HasValue)
                            ? Math.Round(items.Where(b => b.DiemSo.HasValue).Average(b => b.DiemSo!.Value), 1)
                            : 0
                    };
                })
                .ToList();

            var thongKeTheoMonHoc = monHocs
                .Select(m =>
                {
                    var deTheoMon = deThis.Where(d => d.MonHocId == m.Id).ToList();
                    var deIds = deTheoMon.Select(d => d.Id).ToHashSet();
                    var baiTheoMon = baiDaNop.Where(b => deIds.Contains(b.DeThiId)).ToList();
                    var baiCoDiem = baiTheoMon.Where(b => b.DiemSo.HasValue).ToList();

                    return new ThongKeTheoMonHocItem
                    {
                        TenMonHoc = m.TenMonHoc,
                        MaMonHoc = m.MaMonHoc,
                        SoDeThi = deTheoMon.Count,
                        SoCauHoi = cauHois.Count(c => c.MonHocId == m.Id),
                        TongLuotThi = baiTheoMon.Count,
                        SoSinhVien = baiTheoMon.Select(b => b.SinhVienId).Distinct().Count(),
                        DiemTrungBinh = baiCoDiem.Any() ? Math.Round(baiCoDiem.Average(b => b.DiemSo!.Value), 1) : 0,
                        TyLeDat = baiCoDiem.Any() ? Math.Round(baiCoDiem.Count(b => b.DiemSo!.Value >= 5) * 100.0 / baiCoDiem.Count, 1) : 0
                    };
                })
                .OrderByDescending(x => x.TongLuotThi)
                .ThenBy(x => x.TenMonHoc)
                .ToList();

            var topDeThi = deThis
                .Select(d =>
                {
                    var baiTheoDe = baiDaNop.Where(b => b.DeThiId == d.Id && b.DiemSo.HasValue).ToList();
                    return new ThongKeTheoDeThiItem
                    {
                        TenDeThi = d.TenDeThi,
                        TenMonHoc = d.MonHoc?.TenMonHoc ?? "Chưa có môn học",
                        LuotThi = baiTheoDe.Count,
                        DiemTrungBinh = baiTheoDe.Any() ? Math.Round(baiTheoDe.Average(b => b.DiemSo!.Value), 1) : 0,
                        TyLeDat = baiTheoDe.Any() ? Math.Round(baiTheoDe.Count(b => b.DiemSo!.Value >= 5) * 100.0 / baiTheoDe.Count, 1) : 0
                    };
                })
                .Where(x => x.LuotThi > 0)
                .OrderByDescending(x => x.LuotThi)
                .ThenByDescending(x => x.DiemTrungBinh)
                .Take(5)
                .ToList();

            var model = new ThongKeBaoCaoViewModel
            {
                TongSinhVien = users.Count(u => u.VaiTro == "sinhvien"),
                TongGiangVien = users.Count(u => u.VaiTro == "giangvien"),
                TongMonHoc = monHocs.Count,
                TongDeThi = deThis.Count,
                DeThiDangMo = deThis.Count(d => d.IsActive),
                TongCauHoi = cauHois.Count,
                TongLuotThi = baiThis.Count,
                BaiDaNop = baiDaNop.Count,
                BaiDangLam = baiThis.Count(b => b.TrangThai == "danglamthi"),
                DiemTrungBinh = diemTrungBinh,
                TyLeDat = tyLeDat,
                TyLeHoanThanh = baiThis.Any() ? Math.Round(baiDaNop.Count * 100.0 / baiThis.Count, 1) : 0,
                ThongKeTheoNgay = thongKeTheoNgay,
                ThongKeTheoMonHoc = thongKeTheoMonHoc,
                TopDeThi = topDeThi,
                HoatDongGanDay = baiThis
                    .OrderByDescending(b => b.ThoiGianNop ?? b.ThoiGianBatDau)
                    .Take(8)
                    .Select(b => new HoatDongThiGanDayItem
                    {
                        SinhVien = b.SinhVien?.HoTen ?? "Không rõ sinh viên",
                        DeThi = b.DeThi?.TenDeThi ?? "Không rõ đề thi",
                        MonHoc = b.DeThi?.MonHoc?.TenMonHoc ?? "Chưa có môn học",
                        DiemSo = b.DiemSo,
                        SoCauDung = b.SoCauDung,
                        SoCau = b.DeThi?.SoCau ?? 0,
                        ThoiGian = b.ThoiGianNop ?? b.ThoiGianBatDau,
                        TrangThai = b.TrangThai
                    })
                    .ToList()
            };

            return View(model);
        }

        // ===== HỖ TRỢ =====
        public IActionResult HoTro()
        {
            var check = CheckAdminLogin();
            if (check != null) return check;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.SoChoDuyet = SoTaiKhoanChoDuyet();
            return View();
        }

        // ===================================================================
        // ===== DUYỆT TÀI KHOẢN =====
        // ===================================================================

        public IActionResult DuyetTaiKhoan(string trangThai = "cho_duyet", string keyword = "")
        {
            var check = CheckAdminLogin();
            if (check != null) return check;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.TrangThai = trangThai;
            ViewBag.Keyword = keyword;

            // ✅ Lọc tất cả trừ admin — hiện cả sinhvien lẫn giangvien chờ duyệt
            var query = _db.NguoiDung
                .Where(u => u.VaiTro != "admin")
                .AsQueryable();

            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(u => u.TrangThaiDuyet == trangThai);

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(u => u.HoTen.Contains(keyword) || u.Email.Contains(keyword));

            // ✅ Badge tabs đếm tất cả (trừ admin)
            ViewBag.SoChoDuyet = _db.NguoiDung.Count(u => u.VaiTro != "admin" && u.TrangThaiDuyet == "cho_duyet");
            ViewBag.SoDaDuyet = _db.NguoiDung.Count(u => u.VaiTro != "admin" && u.TrangThaiDuyet == "da_duyet");
            ViewBag.SoTuChoi = _db.NguoiDung.Count(u => u.VaiTro != "admin" && u.TrangThaiDuyet == "tu_choi");
            ViewBag.SoBiKhoa = _db.NguoiDung.Count(u => u.VaiTro != "admin" && u.TrangThaiDuyet == "bi_khoa");

            return View(query.OrderByDescending(u => u.NgayTao).ToList());
        }

        [HttpPost]
        public IActionResult DuyetMot(int id, string vaiTro = "sinhvien", string ghiChu = "")
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            // ✅ Chỉ cho phép duyệt với 2 vai trò hợp lệ
            if (vaiTro != "sinhvien" && vaiTro != "giangvien")
                vaiTro = "sinhvien";

            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.IsActive = true;
                user.TrangThaiDuyet = "da_duyet";
                user.VaiTro = vaiTro;
                user.NgayDuyet = DateTime.Now;
                user.GhiChuDuyet = ghiChu;
                _db.SaveChanges();
                _ = _emailService.GuiEmailDaDuyetAsync(user.Email, user.HoTen, vaiTro);

                string roleLabel = vaiTro == "giangvien" ? "Giảng viên" : "Sinh viên";
                TempData["Success"] = $"Đã duyệt tài khoản {user.HoTen} — Vai trò: {roleLabel}!";
            }
            return RedirectToAction("DuyetTaiKhoan");
        }

        [HttpPost]
        public IActionResult DuyetTatCa(string vaiTro = "sinhvien")
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            // ✅ Chỉ cho phép 2 vai trò hợp lệ
            if (vaiTro != "sinhvien" && vaiTro != "giangvien")
                vaiTro = "sinhvien";

            // ✅ Lấy tất cả chờ duyệt (trừ admin)
            var choDuyet = _db.NguoiDung
                .Where(u => u.VaiTro != "admin" && u.TrangThaiDuyet == "cho_duyet")
                .ToList();

            foreach (var u in choDuyet)
            {
                u.IsActive = true;
                u.TrangThaiDuyet = "da_duyet";
                // Bỏ u.VaiTro = vaiTro — giữ nguyên vai trò người dùng đã đăng ký
                u.NgayDuyet = DateTime.Now;
            }
            _db.SaveChanges();

            TempData["Success"] = $"Đã duyệt {choDuyet.Count} tài khoản!";
            return RedirectToAction("DuyetTaiKhoan");
        }

        [HttpPost]
        public IActionResult TuChoiMot(int id, string ghiChu = "")
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.IsActive = false;
                user.TrangThaiDuyet = "tu_choi";
                user.NgayDuyet = DateTime.Now;
                user.GhiChuDuyet = string.IsNullOrEmpty(ghiChu) ? "Không đủ điều kiện" : ghiChu;
                _db.SaveChanges();
                _ = _emailService.GuiEmailTuChoiAsync(user.Email, user.HoTen, user.GhiChuDuyet ?? "");
                TempData["Success"] = $"Đã từ chối tài khoản của {user.HoTen}.";
            }
            return RedirectToAction("DuyetTaiKhoan");
        }

        [HttpPost]
        public IActionResult KhoaTaiKhoan(int id, string ghiChu = "")
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.IsActive = false;
                user.TrangThaiDuyet = "bi_khoa";
                user.GhiChuDuyet = string.IsNullOrEmpty(ghiChu) ? "Vi phạm quy định" : ghiChu;
                _db.SaveChanges();
                TempData["Success"] = $"Đã khóa tài khoản của {user.HoTen}.";
            }
            return RedirectToAction("DuyetTaiKhoan", new { trangThai = "da_duyet" });
        }

        [HttpPost]
        public IActionResult MoKhoaTaiKhoan(int id)
        {
            var check = CheckAdminLogin();
            if (check != null) return check;

            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.IsActive = true;
                user.TrangThaiDuyet = "da_duyet";
                user.NgayDuyet = DateTime.Now;
                user.GhiChuDuyet = null;
                _db.SaveChanges();
                TempData["Success"] = $"Đã mở khóa tài khoản của {user.HoTen}.";
            }
            return RedirectToAction("DuyetTaiKhoan", new { trangThai = "bi_khoa" });
        }
    }
}