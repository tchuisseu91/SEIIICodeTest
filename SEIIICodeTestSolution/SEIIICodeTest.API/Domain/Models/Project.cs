namespace SEIIICodeTest.API.Domain.Models
{
    public class Project
    {
        public Guid ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
    }
}
