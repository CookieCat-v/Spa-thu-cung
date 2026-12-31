
using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;

namespace QuanLy.Services
{
    public class ServiceCatalogService
    {
        private readonly AppDbContext _context;

        public ServiceCatalogService(AppDbContext context)
        {
            _context = context;
        }

        // Lấy tất cả dịch vụ đang hoạt động
        public async Task<List<Service>> GetActiveServicesAsync()
        {
            return await _context.Services
                .AsNoTracking()
                .Include(s => s.Category)
                .Where(s => s.IsActive)
                .OrderBy(s => s.ServiceName)
                .ToListAsync();
        }

        // Tìm dịch vụ theo ID
        public async Task<Service?> GetServiceByIdAsync(int id)
        {
            return await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceId == id);
        }
    }
}
