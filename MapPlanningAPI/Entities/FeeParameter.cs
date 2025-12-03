using System.ComponentModel.DataAnnotations;

namespace MapPlanningAPI.Entities
{
    public class FeeParameter
    {
        [Key]
        public string Key { get; set; } = string.Empty; // Örn: "TEVHID_UNIT_PRICE_2025"

        public decimal Value { get; set; } // Örn: 150.00

        public string Description { get; set; } = string.Empty;
    }
}
