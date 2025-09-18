using FurShield.Models;

namespace FurShield.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalPets { get; set; }
        public int TotalAppointments { get; set; }
        public int TotalVaccinations { get; set; }
        public int TotalInsurance { get; set; }
        public int TotalDocuments { get; set; }
        public int TotalHealthRecords { get; set; }

        // New: recent data
        public List<Appointment> UpcomingAppointments { get; set; } = new();
        public List<Vaccination> RecentVaccinations { get; set; } = new();
        public List<PetInsurance> ActiveInsurances { get; set; } = new();
        public List<Illness> RecentIllnesses { get; set; } = new();
        public List<TreatmentHistory> RecentTreatments { get; set; } = new();
        public List<PetDocument> RecentDocuments { get; set; } = new();
    }
}
