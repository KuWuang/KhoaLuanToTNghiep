using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSinhDeTuDong.Data;
using WebsiteSinhDeTuDong.Models;
using WebsiteSinhDeTuDong.Services;

namespace WebsiteSinhDeTuDong.Controllers
{
    public class GiangVienController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IGroqAiService _groqAiService;

        public GiangVienController(AppDbContext db, IGroqAiService groqAiService)
        {
            _db = db;
            _groqAiService = groqAiService;
        }

        private IActionResult CheckLogin()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(role) || (role != "giangvien" && role != "admin"))
                return RedirectToAction("DangNhap", "Account");

            return null;
        }

        // ===== TRANG CHỦ =====
        public IActionResult Index()
        {
            var check = CheckLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.TongCauHoi = _db.CauHoi.Count();
            ViewBag.TongDeThi = _db.DeThi.Count();
            ViewBag.DeThiActive = _db.DeThi.Count(d => d.IsActive);
            ViewBag.TongBaiThi = _db.BaiThi.Count();

            ViewBag.DeThiGanDay = _db.DeThi
                .Include(d => d.MonHoc)
                .OrderByDescending(d => d.CreatedAt)
                .Take(5)
                .ToList();

            return View();
        }

        public IActionResult NganHangCauHoi(string keyword = "", int? monHocId = null, string mucDo = "", int trang = 1)
        {
            var check = CheckLogin();
            if (check != null) return check;

            const int PAGE_SIZE = 50;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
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

            return View(danhSach);
        }

        // ===== THÊM CÂU HỎI =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemCauHoi(
            string noiDung,
            int monHocId,
            string mucDo,
            string dapAnA,
            string dapAnB,
            string dapAnC,
            string dapAnD,
            string dapAnDung,
            string giaiThich)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var userEmail = HttpContext.Session.GetString("UserEmail");
            var user = _db.NguoiDung.FirstOrDefault(u => u.Email == userEmail);

            if (!string.IsNullOrEmpty(noiDung))
            {
                _db.CauHoi.Add(new CauHoi
                {
                    NoiDung = noiDung,
                    MonHocId = monHocId,
                    MucDo = mucDo,
                    DapAnA = dapAnA,
                    DapAnB = dapAnB,
                    DapAnC = dapAnC,
                    DapAnD = dapAnD,
                    DapAnDung = dapAnDung,
                    GiaiThich = giaiThich,
                    NguoiTaoId = user?.Id,
                    NgayTao = DateTime.Now
                });

                _db.SaveChanges();
                TempData["Success"] = "Thêm câu hỏi thành công!";
            }

            return RedirectToAction("NganHangCauHoi");
        }

        // ===== SỬA CÂU HỎI =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SuaCauHoi(
            int id,
            string noiDung,
            int monHocId,
            string mucDo,
            string dapAnA,
            string dapAnB,
            string dapAnC,
            string dapAnD,
            string dapAnDung,
            string giaiThich)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var cauHoi = _db.CauHoi.FirstOrDefault(c => c.Id == id);

            if (cauHoi != null)
            {
                cauHoi.NoiDung = noiDung;
                cauHoi.MonHocId = monHocId;
                cauHoi.MucDo = mucDo;
                cauHoi.DapAnA = dapAnA;
                cauHoi.DapAnB = dapAnB;
                cauHoi.DapAnC = dapAnC;
                cauHoi.DapAnD = dapAnD;
                cauHoi.DapAnDung = dapAnDung;
                cauHoi.GiaiThich = giaiThich;

                _db.SaveChanges();
                TempData["Success"] = "Cập nhật câu hỏi thành công!";
            }

            return RedirectToAction("NganHangCauHoi");
        }

        // ===== XÓA CÂU HỎI =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaCauHoi(int id)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var cauHoi = _db.CauHoi.FirstOrDefault(c => c.Id == id);

            if (cauHoi != null)
            {
                _db.CauHoi.Remove(cauHoi);
                _db.SaveChanges();
                TempData["Success"] = "Xóa câu hỏi thành công!";
            }

            return RedirectToAction("NganHangCauHoi");
        }

        // ===== TẠO ĐỀ THI =====
        public IActionResult TaoDeThi(int? monHocId = null, string cauHoiIds = "", string lastAiCauHoiIds = "")
        {
            var check = CheckLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.DanhSachMonHoc = _db.MonHoc.OrderBy(m => m.TenMonHoc).ToList();

            if (monHocId.HasValue)
                ViewBag.MonHocId = monHocId.Value;

            if (!string.IsNullOrEmpty(cauHoiIds))
                ViewBag.PreSelectedCauHoiIds = cauHoiIds;

            if (!string.IsNullOrEmpty(lastAiCauHoiIds))
                ViewBag.LastAiCauHoiIds = lastAiCauHoiIds;

            return View();
        }

        // ===== LƯU ĐỀ THI =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LuuDeThi(
            string tenDeThi,
            int monHocId,
            int soCauDe,
            int soCauTrungBinh,
            int soCauKho,
            int thoiGianPhut,
            string selectedCauHoiIds = "",
            string phanQuyen = "tatca")
        {
            var check = CheckLogin();
            if (check != null) return check;

            if (string.IsNullOrEmpty(tenDeThi) || monHocId <= 0)
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin!";
                return RedirectToAction("TaoDeThi");
            }

            var cauHoiIdArray = string.IsNullOrEmpty(selectedCauHoiIds)
                ? new List<int>()
                : selectedCauHoiIds.Split(',')
                    .Where(x => int.TryParse(x.Trim(), out _))
                    .Select(x => int.Parse(x.Trim()))
                    .ToList();

            var soCauTong = cauHoiIdArray.Count > 0
                ? cauHoiIdArray.Count
                : soCauDe + soCauTrungBinh + soCauKho;

            var deThi = new DeThi
            {
                TenDeThi = tenDeThi,
                MonHocId = monHocId,
                SoCau = soCauTong,
                ThoiGianPhut = thoiGianPhut,
                IsActive = true,
                PhanQuyen = phanQuyen,
                CreatedAt = DateTime.Now
            };

            _db.DeThi.Add(deThi);
            _db.SaveChanges();

            if (cauHoiIdArray.Count > 0)
            {
                int thuTu = 1;

                foreach (var cauHoiId in cauHoiIdArray)
                {
                    var cauHoi = _db.CauHoi.FirstOrDefault(c => c.Id == cauHoiId);

                    if (cauHoi != null)
                    {
                        _db.DeThiCauHoi.Add(new DeThiCauHoi
                        {
                            DeThiId = deThi.Id,
                            CauHoiId = cauHoiId,
                            ThuTu = thuTu
                        });

                        thuTu++;
                    }
                }
            }
            else
            {
                var cauHoiDe = _db.CauHoi
                    .Where(c => c.MonHocId == monHocId && c.MucDo == "de")
                    .OrderBy(_ => Guid.NewGuid())
                    .Take(soCauDe)
                    .ToList();

                var cauHoiTB = _db.CauHoi
                    .Where(c => c.MonHocId == monHocId && c.MucDo == "trungbinh")
                    .OrderBy(_ => Guid.NewGuid())
                    .Take(soCauTrungBinh)
                    .ToList();

                var cauHoiKho = _db.CauHoi
                    .Where(c => c.MonHocId == monHocId && c.MucDo == "kho")
                    .OrderBy(_ => Guid.NewGuid())
                    .Take(soCauKho)
                    .ToList();

                var tatCaCauHoi = cauHoiDe
                    .Concat(cauHoiTB)
                    .Concat(cauHoiKho)
                    .ToList();

                int thuTu = 1;

                foreach (var ch in tatCaCauHoi)
                {
                    _db.DeThiCauHoi.Add(new DeThiCauHoi
                    {
                        DeThiId = deThi.Id,
                        CauHoiId = ch.Id,
                        ThuTu = thuTu
                    });

                    thuTu++;
                }
            }

            _db.SaveChanges();

            TempData["Success"] = $"Tạo đề thi '{tenDeThi}' thành công với {soCauTong} câu!";
            return RedirectToAction("TaoDeThi");
        }

        // ===== API: LOAD CÂU HỎI THEO MÔN HỌC =====
        [HttpGet]
        public IActionResult GetCauHoiByMonHoc(int monHocId)
        {
            var cauHoiList = _db.CauHoi
                .Where(c => c.MonHocId == monHocId)
                .OrderBy(c => c.MucDo)
                .ThenBy(c => c.NgayTao)
                .ToList();

            var result = cauHoiList.Select(c => new
            {
                id = c.Id,
                noiDung = c.NoiDung,
                mucDo = c.MucDo,
                mucDoLabel = c.MucDo == "de" ? "Dễ" :
                             c.MucDo == "trungbinh" ? "Trung bình" : "Khó",
                mucDoColor = c.MucDo == "de" ? "text-blue-700" :
                              c.MucDo == "trungbinh" ? "text-yellow-700" : "text-red-700",
                dapAnA = c.DapAnA,
                dapAnB = c.DapAnB,
                dapAnC = c.DapAnC,
                dapAnD = c.DapAnD,
                dapAnDung = c.DapAnDung,
                giaiThich = c.GiaiThich
            }).ToList();

            return Json(new
            {
                success = true,
                cauHoiList = result
            });
        }
        [HttpGet]
        public IActionResult GetCauHoiById(int id)
        {
            var cau = _db.CauHoi.AsNoTracking().FirstOrDefault(c => c.Id == id);
            if (cau == null) return NotFound();
            return Json(new
            {
                noiDung = cau.NoiDung,
                monHocId = cau.MonHocId,
                mucDo = cau.MucDo,
                dapAnA = cau.DapAnA,
                dapAnB = cau.DapAnB,
                dapAnC = cau.DapAnC,
                dapAnD = cau.DapAnD,
                dapAnDung = cau.DapAnDung,
                giaiThich = cau.GiaiThich
            });
        }
        // ===== API: SINH ĐỀ NGẪU NHIÊN =====
        [HttpGet]
        public IActionResult SinhDeNgauNhien(int monHocId, int soCauDe = 0, int soCauTrungBinh = 0, int soCauKho = 0)
        {
            var check = CheckLogin();
            if (check != null) return Json(new { success = false, message = "Chưa đăng nhập" });

            if (monHocId <= 0)
                return Json(new { success = false, message = "Vui lòng chọn môn học!" });

            int tongSoCau = soCauDe + soCauTrungBinh + soCauKho;
            if (tongSoCau <= 0)
                return Json(new { success = false, message = "Vui lòng nhập số câu cần sinh!" });

            var rng = new Random();

            var idsDe = _db.CauHoi
                .Where(c => c.MonHocId == monHocId && c.MucDo == "de")
                .Select(c => c.Id).ToList()
                .OrderBy(_ => rng.Next()).Take(soCauDe).ToList();

            var idsTrungBinh = _db.CauHoi
                .Where(c => c.MonHocId == monHocId && c.MucDo == "trungbinh")
                .Select(c => c.Id).ToList()
                .OrderBy(_ => rng.Next()).Take(soCauTrungBinh).ToList();

            var idsKho = _db.CauHoi
                .Where(c => c.MonHocId == monHocId && c.MucDo == "kho")
                .Select(c => c.Id).ToList()
                .OrderBy(_ => rng.Next()).Take(soCauKho).ToList();

            var selectedIds = idsDe.Concat(idsTrungBinh).Concat(idsKho).ToList();

            // Thống kê số câu thực tế lấy được
            int thucTeDe = idsDe.Count;
            int thucTeTrungBinh = idsTrungBinh.Count;
            int thucTeKho = idsKho.Count;

            string canhBao = "";
            if (thucTeDe < soCauDe)
                canhBao += $"Chỉ có {thucTeDe}/{soCauDe} câu dễ. ";
            if (thucTeTrungBinh < soCauTrungBinh)
                canhBao += $"Chỉ có {thucTeTrungBinh}/{soCauTrungBinh} câu trung bình. ";
            if (thucTeKho < soCauKho)
                canhBao += $"Chỉ có {thucTeKho}/{soCauKho} câu khó. ";

            return Json(new
            {
                success = true,
                selectedIds,
                thucTeDe,
                thucTeTrungBinh,
                thucTeKho,
                canhBao = canhBao.Trim()
            });
        }
        // ===== API: LẤY CÂU HỎI VỪA ĐƯỢC AI TẠO =====
        [HttpGet]
        public IActionResult GetLastAiCauHoi(int monHocId)
        {
            var cutoffTime = DateTime.Now.AddHours(-1);

            var cauHoiList = _db.CauHoi
                .Where(c => c.MonHocId == monHocId && c.NgayTao >= cutoffTime)
                .OrderByDescending(c => c.NgayTao)
                .Take(50)
                .ToList();

            var result = cauHoiList.Select(c => new
            {
                id = c.Id,
                noiDung = c.NoiDung,
                mucDo = c.MucDo,
                mucDoLabel = c.MucDo == "de" ? "Dễ" :
                             c.MucDo == "trungbinh" ? "Trung bình" : "Khó",
                dapAnA = c.DapAnA,
                dapAnB = c.DapAnB,
                dapAnC = c.DapAnC,
                dapAnD = c.DapAnD,
                dapAnDung = c.DapAnDung,
                giaiThich = c.GiaiThich
            }).ToList();

            return Json(new
            {
                success = true,
                cauHoiList = result
            });
        }

        // ===== API: KIỂM TRA ĐỀ THI =====
        [HttpPost]
        public IActionResult KiemTraDeThi([FromBody] KiemTraDeThiRequest request)
        {
            if (request == null)
                return Json(new { success = false, message = "Dữ liệu không hợp lệ!" });

            if (string.IsNullOrEmpty(request.tenDeThi))
                return Json(new { success = false, message = "Vui lòng nhập tên đề thi!" });

            if (request.monHocId <= 0)
                return Json(new { success = false, message = "Vui lòng chọn môn học!" });

            if (request.selectedCauHoiIds == null || request.selectedCauHoiIds.Count == 0)
                return Json(new { success = false, message = "Vui lòng chọn câu hỏi!" });

            var cauHoiList = _db.CauHoi
                .Where(c => request.selectedCauHoiIds.Contains(c.Id))
                .ToList();

            return Json(new
            {
                success = true,
                tongCau = request.selectedCauHoiIds.Count,
                soCauDe = cauHoiList.Count(c => c.MucDo == "de"),
                soCauTB = cauHoiList.Count(c => c.MucDo == "trungbinh"),
                soCauKho = cauHoiList.Count(c => c.MucDo == "kho")
            });
        }

        // ===== AI SINH CÂU HỎI TỪ FILE =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AiSinhCauHoi(IFormFile file, int monHocId, int soCau = 10)
        {
            var check = CheckLogin();

            if (check != null)
                return Json(new { success = false, message = "Chưa đăng nhập!" });

            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "Vui lòng chọn file!" });

            var ext = Path.GetExtension(file.FileName).ToLower();

            if (ext != ".pdf" && ext != ".docx")
                return Json(new { success = false, message = "Chỉ hỗ trợ file PDF và DOCX!" });

            string textContent = "";

            try
            {
                if (ext == ".pdf")
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    ms.Position = 0;

                    using var reader = new iTextSharp.text.pdf.PdfReader(ms.ToArray());
                    var sb = new System.Text.StringBuilder();

                    for (int i = 1; i <= reader.NumberOfPages; i++)
                    {
                        sb.Append(iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, i));
                    }

                    textContent = sb.ToString();
                }
                else
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    ms.Position = 0;

                    using var doc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(ms, false);
                    textContent = doc.MainDocumentPart?.Document?.Body?.InnerText ?? "";
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi đọc file: " + ex.Message
                });
            }

            if (string.IsNullOrWhiteSpace(textContent))
            {
                return Json(new
                {
                    success = false,
                    message = "File không có nội dung!"
                });
            }

            if (textContent.Length > 6000)
            {
                textContent = textContent.Substring(0, 6000);
            }

            try
            {
                var cauHoiList = await _groqAiService.SinhCauHoiAsync(textContent, soCau);

                return Json(new
                {
                    success = true,
                    cauHoiList = cauHoiList,
                    monHocId = monHocId
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi xử lý AI: " + ex.Message
                });
            }
        }

        // ===== LƯU CÂU HỎI TỪ AI =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LuuCauHoiAi([FromBody] LuuCauHoiAiRequest request)
        {
            var check = CheckLogin();

            if (check != null)
                return Json(new { success = false, message = "Chưa đăng nhập!" });

            if (request == null || request.CauHoiList == null || request.CauHoiList.Count == 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Không có câu hỏi để lưu!"
                });
            }

            var userEmail = HttpContext.Session.GetString("UserEmail");
            var user = _db.NguoiDung.FirstOrDefault(u => u.Email == userEmail);

            var cauHoiEntities = new List<CauHoi>();
            int saved = 0;

            foreach (var cau in request.CauHoiList)
            {
                if (string.IsNullOrWhiteSpace(cau.NoiDung))
                    continue;

                var newCauHoi = new CauHoi
                {
                    NoiDung = cau.NoiDung,
                    MonHocId = request.MonHocId,
                    MucDo = string.IsNullOrWhiteSpace(cau.MucDo) ? "trungbinh" : cau.MucDo,
                    DapAnA = cau.DapAnA ?? "",
                    DapAnB = cau.DapAnB ?? "",
                    DapAnC = cau.DapAnC ?? "",
                    DapAnD = cau.DapAnD ?? "",
                    DapAnDung = string.IsNullOrWhiteSpace(cau.DapAnDung) ? "A" : cau.DapAnDung,
                    GiaiThich = cau.GiaiThich,
                    NguoiTaoId = user?.Id,
                    NgayTao = DateTime.Now
                };

                _db.CauHoi.Add(newCauHoi);
                cauHoiEntities.Add(newCauHoi);
                saved++;
            }

            _db.SaveChanges();

            var lastAiCauHoiIds = cauHoiEntities
                .Select(c => c.Id)
                .ToList();

            return Json(new
            {
                success = true,
                saved = saved,
                monHocId = request.MonHocId,
                lastAiCauHoiIds = lastAiCauHoiIds
            });
        }

        // ===== QUẢN LÝ ĐỀ THI =====
        public IActionResult QuanLyDeThi(string keyword = "", int? monHocId = null)
        {
            var check = CheckLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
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

            return View(query.OrderByDescending(d => d.CreatedAt).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaDeThi(int id)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var deThi = _db.DeThi.FirstOrDefault(d => d.Id == id);

            if (deThi != null)
            {
                _db.DeThi.Remove(deThi);
                _db.SaveChanges();
                TempData["Success"] = "Xóa đề thi thành công!";
            }

            return RedirectToAction("QuanLyDeThi");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var deThi = _db.DeThi.FirstOrDefault(d => d.Id == id);

            if (deThi != null)
            {
                deThi.IsActive = !deThi.IsActive;
                _db.SaveChanges();

                TempData["Success"] = deThi.IsActive
                    ? "Đã kích hoạt đề thi!"
                    : "Đã ẩn đề thi!";
            }

            return RedirectToAction("QuanLyDeThi");
        }

        // ===== KỲ THI =====
        public IActionResult KyThi()
        {
            var check = CheckLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            var danhSach = _db.DeThi
                .Include(d => d.MonHoc)
                .Where(d => d.IsActive)
                .OrderByDescending(d => d.CreatedAt)
                .ToList();

            foreach (var de in danhSach)
            {
                ViewData[$"SoLuot_{de.Id}"] = _db.BaiThi.Count(b => b.DeThiId == de.Id && (b.TrangThai == "danop" || b.TrangThai == "cham_xong"));
            }

            return View(danhSach);
        }

        // ===== KẾT QUẢ =====
        public IActionResult KetQua(int? monHocId = null, int? deThiId = null, int? sinhVienId = null, string? tuKhoa = null)
        {
            var check = CheckLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.DanhSachMonHoc = _db.MonHoc.OrderBy(m => m.TenMonHoc).ToList();

            ViewBag.DanhSachDeThi = _db.DeThi
                .Include(d => d.MonHoc)
                .OrderBy(d => d.TenDeThi)
                .ToList();

            ViewBag.DanhSachSinhVien = _db.NguoiDung
                .Where(u => u.VaiTro == "sinhvien")
                .OrderBy(u => u.HoTen)
                .ToList();

            ViewBag.MonHocId = monHocId;
            ViewBag.DeThiId = deThiId;
            ViewBag.SinhVienId = sinhVienId;
            ViewBag.TuKhoa = tuKhoa ?? "";

            var query = _db.BaiThi
                .Include(b => b.SinhVien)
                .Include(b => b.DeThi)
                    .ThenInclude(d => d.MonHoc)
                .Where(b => b.TrangThai == "danop" || b.TrangThai == "cham_xong")
                .AsQueryable();

            if (monHocId.HasValue)
                query = query.Where(b => b.DeThi != null && b.DeThi.MonHocId == monHocId.Value);

            if (deThiId.HasValue)
                query = query.Where(b => b.DeThiId == deThiId.Value);

            if (sinhVienId.HasValue)
                query = query.Where(b => b.SinhVienId == sinhVienId.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var keyword = tuKhoa.Trim().ToLower();

                query = query.Where(b =>
                    b.SinhVien != null &&
                    (
                        b.SinhVien.HoTen != null && b.SinhVien.HoTen.ToLower().Contains(keyword) ||
                        b.SinhVien.Email != null && b.SinhVien.Email.ToLower().Contains(keyword) ||
                        b.SinhVien.MaDinhDanh != null && b.SinhVien.MaDinhDanh.ToLower().Contains(keyword)
                    ));
            }

            var danhSach = query
                .OrderByDescending(b => b.ThoiGianNop)
                .ToList();

            ViewBag.TongBaiThi = danhSach.Count;

            ViewBag.DiemTrungBinh = danhSach.Any(b => b.DiemSo.HasValue)
                ? danhSach.Where(b => b.DiemSo.HasValue).Average(b => b.DiemSo.Value)
                : 0;

            return View(danhSach);
        }

        // ===== LỚP HỌC =====
        public IActionResult LopHoc()
        {
            var check = CheckLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            var sinhVienList = _db.NguoiDung
                .Where(u => u.VaiTro == "sinhvien")
                .OrderBy(u => u.HoTen)
                .ToList();

            ViewBag.TongSinhVien = sinhVienList.Count;

            return View(sinhVienList);
        }

        // ===== HỖ TRỢ =====
        public IActionResult HoTro()
        {
            var check = CheckLogin();
            if (check != null) return check;

            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            return View();
        }
    }
        // ===================== DTOs =====================
        public class KiemTraDeThiRequest
        {
            public string tenDeThi { get; set; } = "";
            public int monHocId { get; set; }
            public List<int> selectedCauHoiIds { get; set; } = new();
            public int thoiGianPhut { get; set; }
        }

        public class CauHoiAiDto
        {
            public string NoiDung { get; set; } = "";
            public string DapAnA { get; set; } = "";
            public string DapAnB { get; set; } = "";
            public string? DapAnC { get; set; }
            public string? DapAnD { get; set; }
            public string DapAnDung { get; set; } = "A";
            public string MucDo { get; set; } = "trungbinh";
            public string? GiaiThich { get; set; }
        }

        public class LuuCauHoiAiRequest
        {
            public int MonHocId { get; set; }
            public List<CauHoiAiDto> CauHoiList { get; set; } = new();
        }
    }