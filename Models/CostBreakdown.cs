namespace KickBlastJudo.Models
{
    public class CostBreakdown
    {
        public decimal TrainingCost { get; set; } = decimal.Zero;
        public decimal CoachingCost { get; set; } = decimal.Zero;
        public decimal CompetitionCost { get; set; } = decimal.Zero;
        public decimal TotalCost { get; set; } = decimal.Zero;
    }
}
