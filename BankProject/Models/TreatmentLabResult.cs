using FurShield.Models;

namespace FurShield.Models
{
    public class TreatmentLabResult
    {
        public int Id { get; set; }
        public int TreatmentHistoryId { get; set; }
        public string ImagePath { get; set; }

        public TreatmentHistory TreatmentHistory { get; set; }
    }

}
