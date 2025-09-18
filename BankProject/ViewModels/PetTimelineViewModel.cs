using FurShield.Models;

namespace FurShield.ViewModels
{
    public class PetTimelineViewModel
    {
        public Pet Pet { get; set; }
        public List<TimelineEvent> Timeline { get; set; }
        public List<TreatmentHistory> TreatmentHistories { get; set; } // Add this if not present
    }

}
