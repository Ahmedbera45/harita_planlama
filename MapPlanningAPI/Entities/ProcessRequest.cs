using System;

namespace MapPlanningAPI.Entities
{
    public class ProcessRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int UserId { get; set; } // Başlatan kullanıcı Id

        public string ParcelInfo { get; set; } = string.Empty; // JSON formatında parsel snapshot

        public string ProcessType { get; set; } = string.Empty; // "TEVHID", "IFRAZ", "RUHSAT"

        public decimal CalculatedAmount { get; set; }

        public string Status { get; set; } = "PENDING"; // Varsayılan "PENDING"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
