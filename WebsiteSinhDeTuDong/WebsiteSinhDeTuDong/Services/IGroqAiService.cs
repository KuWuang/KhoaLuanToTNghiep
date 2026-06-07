using WebsiteSinhDeTuDong.Controllers;

namespace WebsiteSinhDeTuDong.Services
{
    public interface IGroqAiService
    {
        Task<List<CauHoiAiDto>?> SinhCauHoiAsync(string textContent, int soCau);
    }
}