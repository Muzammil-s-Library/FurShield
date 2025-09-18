namespace FurShield.ViewModels
{
    public class TimeSlotViewModel
    {
        public string Label { get; set; } = "";
        public TimeSpan From { get; set; }
        public TimeSpan To { get; set; }
        public int Remaining { get; set; }
        public bool IsAvailable => Remaining > 0;
        public string FromText => From.ToString(@"hh\:mm");
        public string ToText => To.ToString(@"hh\:mm");
    }

}
