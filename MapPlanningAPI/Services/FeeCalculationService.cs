using MapPlanningAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace MapPlanningAPI.Services
{
    public interface IFeeCalculationService
    {
        Task<decimal> CalculateFeeAsync(string processType, decimal area);
    }

    public class FeeCalculationService : IFeeCalculationService
    {
        private readonly AppDbContext _context;

        public FeeCalculationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> CalculateFeeAsync(string processType, decimal area)
        {
            // Veritabanından parametreyi çek
            string paramKey = $"{processType.ToUpper()}_UNIT_PRICE";

            var feeParam = await _context.FeeParameters.FindAsync(paramKey);

            if (feeParam == null)
            {
                // Parametre yoksa varsayılan 0 dön veya hata fırlat.
                // Güvenli olması açısından 0 dönüyorum, ancak loglanabilir.
                return 0;
            }

            return area * feeParam.Value;
        }
    }
}
