namespace FurShield.Models
{
    public class PetDocument
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentUrl { get; set; }
        public string DocumentType { get; set; } // e.g. "X-Ray", "Certificate", etc.
        public DateTime UploadDate { get; set; }

        // Navigation
        public Pet Pet { get; set; }
    }

}
