using MailKit.Net.Smtp;
using MimeKit;

namespace WebsiteSinhDeTuDong.Services
{
    public interface IEmailService
    {
        Task GuiEmailDaDuyetAsync(string toEmail, string hoTen, string vaiTro);
        Task GuiEmailTuChoiAsync(string toEmail, string hoTen, string ghiChu);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task GuiEmailDaDuyetAsync(string toEmail, string hoTen, string vaiTro)
        {
            string roleLabel = vaiTro == "giangvien" ? "Giảng viên" : "Sinh viên";
            var body = $@"
                <h2>Chào {hoTen},</h2>
                <p>Tài khoản của bạn đã được <strong>xét duyệt thành công</strong>.</p>
                <p>Vai trò: <strong>{roleLabel}</strong></p>
                <p>Bạn có thể đăng nhập và sử dụng hệ thống ngay bây giờ.</p>
                <p>Chúc bạn một ngày tốt lành</p>
                <br/>
                <p>Trân trọng,<br/>Ban quản trị</p>";

            await GuiEmail(toEmail, "✅ Tài khoản đã được duyệt", body);
        }

        public async Task GuiEmailTuChoiAsync(string toEmail, string hoTen, string ghiChu)
        {
            var body = $@"
                <h2>Chào {hoTen},</h2>
                <p>Rất tiếc, tài khoản của bạn đã bị <strong>từ chối</strong>.</p>
                <p>Lý do: {ghiChu}</p>
                <p>Vui lòng liên hệ ban quản trị nếu cần hỗ trợ.</p>";

            await GuiEmail(toEmail, "❌ Tài khoản bị từ chối", body);
        }

        private async Task GuiEmail(string toEmail, string subject, string htmlBody)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(
                    _config["Email:TenHienThi"],
                    _config["Email:TaiKhoan"]));
                message.To.Add(MailboxAddress.Parse(toEmail));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = htmlBody };

                using var client = new SmtpClient();
                await client.ConnectAsync("smtp.gmail.com", 587, false); // ← đổi sang 587
                await client.AuthenticateAsync(
                    _config["Email:TaiKhoan"],
                    _config["Email:MatKhau"]);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("LỖI GỬI MAIL: " + ex.Message);
            }
        }
    }
}