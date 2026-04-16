using NormalWebAPI.Models;

namespace NormalWebAPI.Services
{
    public interface IBrandService
    {
        Task<List<Brand>> GetAllBrands();
        Task<Brand?> GetBrandById(int id);
    }
}
