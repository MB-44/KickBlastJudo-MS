namespace KickBlastJudo.Models
{
    public class Athlete
    {
        public int AthleteID { get; set; }
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string TrainingPlan { get; set; } = string.Empty;
        public decimal CurrentWeight { get; set; } = decimal.Zero;
        public string CompetitionCategory { get; set; } = string.Empty;
        public int CompetitionsThisMonth { get; set; } = 0;
        public int PrivateCoachingHours { get; set; } = 0;
    }
}
