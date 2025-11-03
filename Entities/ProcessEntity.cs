namespace TestBackgroundServices.Entities
{
    public class ProcessEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? UserId { get; set; }
        public string? Details { get; set; }
    }
}
