namespace KickBlastJudo.Models
{
    public class Prices
    {
        public int ID { get; set; }
        public decimal BeginnerWeeklyFee { get; set; } = 250.00m;
        public decimal IntermediateWeeklyFee { get; set; } = 300.00m;
        public decimal EliteWeeklyFee { get; set; } = 350.00m;
        public decimal PrivateCoachingHourlyRate { get; set; } = 90.50m;
        public decimal CompetitionEntryFee { get; set; } = 220.00m;
        public int WeeksPerMonth { get; set; } = 4;
    }
}



