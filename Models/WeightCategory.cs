namespace KickBlastJudo.Models
{
    public class WeightCategory
    {
        public string CategoryName { get; set; } = string.Empty;

        public int UpperLimit { get; set; } = 0;
        
        public int LowerLimit { get; set; } = 0;
    }
}
