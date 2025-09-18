namespace FurShield.ViewModels
{
    public class TimelineEvent
    {
        public DateTime Date { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Type { get; set; } // Vaccination, Illness, Treatment
    }

}
