namespace KickBlastJudo.Models
{
    public class AthleteHistory
    {
        public int HistoryID { get; set; }
        public int AthleteID { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public DateTime ChangeDate { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string OldValue { get; set; } = string.Empty;
        public string NewValue { get; set; } = string.Empty;
        public string ChangeType { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
