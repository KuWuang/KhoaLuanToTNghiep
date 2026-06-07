using Microsoft.AspNetCore.Mvc;
using WebsiteSinhDeTuDong.Data;
using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // ===== ĐĂNG NHẬP =====
        [HttpGet]
        public IActionResult DangNhap()
        {
            ViewBag.Error = "";
            ViewBag.VaiTroChon = "sinhvien";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangNhap(string email, string password, string vaiTro, bool remember = false)
        {
            // Mặc định sinhvien nếu không truyền lên
            if (string.IsNullOrWhiteSpace(vaiTro))
                vaiTro = "sinhvien";

            ViewBag.VaiTroChon = vaiTro; // giữ lại tab khi có lỗi

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            // ✅ Tìm tài khoản theo email + vai trò được chọn
            //    Cùng email nhưng khác vai trò → tài khoản khác nhau
            var account = _db.NguoiDung.FirstOrDefault(u =>
                u.Email.ToLower() == email.Trim().ToLower() &&
                u.MatKhau == password &&
                u.VaiTro == vaiTro);

            if (account == null)
            {
                ViewBag.Error = $"Không tìm thấy tài khoản hoặc sai mật khẩu";
                return View();
            }

            // Kiểm tra trạng thái duyệt
            if (account.TrangThaiDuyet != "da_duyet")
            {
                ViewBag.Error = account.TrangThaiDuyet switch
                {
                    "cho_duyet" => "Tài khoản đang chờ Admin xét duyệt. Vui lòng đợi thông báo!",
                    "tu_choi" => "Tài khoản đã bị từ chối. Vui lòng liên hệ quản trị viên!",
                    "bi_khoa" => "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên!",
                    _ => "Tài khoản chưa được xét duyệt!"
                };
                return View();
            }

            // Đăng nhập thành công
            HttpContext.Session.SetInt32("UserId", account.Id);
            HttpContext.Session.SetString("UserEmail", account.Email);
            HttpContext.Session.SetString("UserRole", account.VaiTro);
            HttpContext.Session.SetString("UserName", account.HoTen);

            TempData["DangNhapSuccess"] = $"Đăng nhập thành công";

            return account.VaiTro switch
            {
                "admin" => RedirectToAction("BangAdmin", "Admin"),
                "giangvien" => RedirectToAction("Index", "GiangVien"),
                "sinhvien" => RedirectToAction("BangSv", "SinhVien"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        // ===== ĐĂNG KÝ =====
        [HttpGet]
        public IActionResult DangKy()
        {
            ViewBag.VaiTroChon = "sinhvien";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangKy(string email, string password, string hoTen, string confirmPassword, string vaiTro, string maDinhDanh = null)
        {
            // Mặc định sinhvien
            if (string.IsNullOrWhiteSpace(vaiTro))
                vaiTro = "sinhvien";

            ViewBag.VaiTroChon = vaiTro; // giữ tab khi có lỗi

            // --- Kiểm tra đầu vào ---
            if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(hoTen))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View();
            }

            if (password.Length < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự!";
                return View();
            }

            string emailTrimmed = email.Trim().ToLower();

            // ✅ Chỉ chấp nhận 2 vai trò qua form đăng ký: sinhvien & giangvien
            //    Admin do Super Admin tạo thủ công, không đăng ký qua form này
            if (vaiTro != "sinhvien" && vaiTro != "giangvien")
            {
                ViewBag.Error = "Vai trò không hợp lệ!";
                return View();
            }

            // ✅ Kiểm tra email + vai trò trùng
            //    Cùng email có thể tồn tại với 2 vai trò khác nhau (SV & GV)
            var existing = _db.NguoiDung.FirstOrDefault(u =>
                u.Email.ToLower() == emailTrimmed &&
                u.VaiTro == vaiTro);

            if (existing != null)
            {
                ViewBag.Error = existing.TrangThaiDuyet == "cho_duyet"
                    ? $"Email này đã đăng ký vai trò {LabelVaiTro(vaiTro)} và đang chờ xét duyệt!"
                    : $"Email này đã có tài khoản {LabelVaiTro(vaiTro)}. Vui lòng dùng email khác!";
                return View();
            }

            // Kiểm tra mã định danh
            var ma = maDinhDanh?.Trim() ?? "";
            if (string.IsNullOrEmpty(ma))
            {
                ViewBag.Error = "Vui lòng nhập mã định danh!";
                return View();
            }

            if (vaiTro == "sinhvien" && !System.Text.RegularExpressions.Regex.IsMatch(ma, @"^SVS\d+$"))
            {
                ViewBag.Error = "Bạn không thuộc đối tượng sử dụng";
                return View();
            }

            if (vaiTro == "giangvien" && !System.Text.RegularExpressions.Regex.IsMatch(ma, @"^GVG\d+$"))
            {
                ViewBag.Error = "Bạn không thuộc đối tượng sử dụng";
                return View();
            }

            // --- Tạo tài khoản mới ---
            var newUser = new NguoiDung
            {
                Email = emailTrimmed,
                MatKhau = password,
                HoTen = hoTen.Trim(),
                MaDinhDanh = maDinhDanh?.Trim() ?? "",
                VaiTro = vaiTro,          // sinhvien hoặc giangvien
                IsActive = false,
                TrangThaiDuyet = "cho_duyet",      // cần Admin duyệt
                NgayTao = DateTime.Now,
            };

            _db.NguoiDung.Add(newUser);
            _db.SaveChanges();

            // Chuyển sang trang chờ duyệt
            TempData["DangKySuccess"] = hoTen.Trim();
            return RedirectToAction("ChoXetDuyet");
        }

        // ===== TRANG CHỜ XÉT DUYỆT =====
        [HttpGet]
        public IActionResult ChoXetDuyet()
        {
            return View();
        }

        // ===== ĐĂNG XUẤT =====
        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            TempData["DangXuatSuccess"] = "Đăng xuất thành công";
            return RedirectToAction("DangNhap", "Account");
        }
        [HttpGet]
        public IActionResult ChinhSuaThongTin()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("DangNhap");
            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == userId);
            if (user == null) return RedirectToAction("DangNhap");
            return View(user);
        }

        [HttpPost]
        public IActionResult ChinhSuaThongTin(string hoTen, string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("DangNhap");
            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == userId);
            if (user == null) return RedirectToAction("DangNhap");

            if (!string.IsNullOrWhiteSpace(hoTen))
            {
                user.HoTen = hoTen.Trim();
                HttpContext.Session.SetString("UserName", user.HoTen);
            }

            if (!string.IsNullOrWhiteSpace(matKhauMoi))
            {
                if (user.MatKhau != matKhauCu)
                {
                    TempData["Error"] = "Mật khẩu cũ không đúng!";
                    return RedirectToAction("ChinhSuaThongTin");
                }
                if (matKhauMoi != xacNhanMatKhau)
                {
                    TempData["Error"] = "Xác nhận mật khẩu không khớp!";
                    return RedirectToAction("ChinhSuaThongTin");
                }
                if (matKhauMoi.Length < 6)
                {
                    TempData["Error"] = "Mật khẩu mới phải từ 6 ký tự!";
                    return RedirectToAction("ChinhSuaThongTin");
                }
                user.MatKhau = matKhauMoi;
            }

            _db.SaveChanges();
            TempData["Success"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("ChinhSuaThongTin");
        }
        // ===== HELPER =====
        private static string LabelVaiTro(string vaiTro) => vaiTro switch
        {
            "sinhvien" => "Sinh viên",
            "giangvien" => "Giảng viên",
            "admin" => "Admin",
            _ => vaiTro
        };
    }
}