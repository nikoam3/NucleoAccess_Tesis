namespace NucleoAccess.Data.Models
{
    public class Tasks
    {
        public int TaskId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ZoneId { get; set; }
        public decimal Limit { get; set; }

    }
}
