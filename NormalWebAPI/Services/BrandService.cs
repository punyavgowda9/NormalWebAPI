using Microsoft.EntityFrameworkCore;
using NormalWebAPI.Models;

namespace NormalWebAPI.Services
{
    public class BrandService : IBrandService
    {
        private readonly BykeStoresContext bykeContext;
        public BrandService(BykeStoresContext bykeContext)
        {
            this.bykeContext = bykeContext;
        }

        public async Task<List<Brand>> GetAllBrands()
        {
            return await bykeContext.Brands.ToListAsync();
        }

        public async Task<Brand?> GetBrandById(int id)
        {
            return await bykeContext.Brands.FirstOrDefaultAsync(b => b.BrandId == id);
        }
    }
}
