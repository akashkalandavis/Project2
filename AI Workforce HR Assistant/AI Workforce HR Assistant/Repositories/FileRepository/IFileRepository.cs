using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AI_Workforce_HR_Assistant.Repositories.FileRepository
{
    public interface IFileRepository
    {
        Task<string> SaveTemporaryFileAsync(IFormFile file);
        Task DeleteTemporaryFileAsync(string filePath);
    }
}
