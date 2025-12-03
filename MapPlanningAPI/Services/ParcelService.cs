using MapPlanningAPI.Data;
using MapPlanningAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace MapPlanningAPI.Services
{
    public interface IParcelService
    {
        Task<Parcel?> GetParcelAsync(int ada, int parsel);
    }

    public class ParcelService : IParcelService
    {
        private readonly LegacyDbContext _context;

        public ParcelService(LegacyDbContext context)
        {
            _context = context;
        }

        public async Task<Parcel?> GetParcelAsync(int ada, int parsel)
        {
            return await _context.Parcels
                .FirstOrDefaultAsync(p => p.CityBlock == ada && p.ParcelNo == parsel);
        }
    }
}
