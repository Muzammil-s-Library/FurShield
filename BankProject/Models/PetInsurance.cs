namespace FurShield.Models
{
    public class PetInsurance
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string PolicyNumber { get; set; }
        public string Provider { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public decimal PremiumAmount { get; set; }
        public string InsuranceDocumentUrl { get; set; }

        // Navigation
        public Pet Pet { get; set; }
    }

}
