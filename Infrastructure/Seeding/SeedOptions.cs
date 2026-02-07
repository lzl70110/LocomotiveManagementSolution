namespace LocomotiveManagement.Infrastructure.Seeding
{
    public class SeedOptions
    {
        public List<LocomotiveSeedItem> Locomotives { get; set; } = new();
    }

    public class LocomotiveSeedItem
    {
        public string Number { get; set; } = null!;
        public string? LocomotiveType { get; set; }   // "Shunter", "Mainline", ...
        public string? MeasuringUnit { get; set; }    // "Mh" or "Km"
        public int WheelMeasuringPeriod { get; set; } = 30;
        public int InterPlannedRepairPeriod { get; set; } = 30;
        public string? Comment { get; set; }
    }
}