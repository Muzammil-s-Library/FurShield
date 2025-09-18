using FurShield.Models;
using FurShield.Data;
using FurShield.Models;

namespace FurShield.ViewModels
{
    public class AppointmentViewModel
    {
        public Appointment Appointment { get; set; } = new Appointment();
        public ApplicationUser Vet { get; set; }
        public List<Pet> Pets { get; set; } = new List<Pet>();
        public List<string> AlternativeSlots { get; set; } = new List<string>();

        // convenience props for form
        public string VeterinarianId { get; set; }
        public int PetId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string Reason { get; set; }
    }
}

