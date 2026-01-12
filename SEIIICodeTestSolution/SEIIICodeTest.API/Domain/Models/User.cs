namespace SEIIICodeTest.API.Domain.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public List<Project> SelectedProjects { get; set; } = [];
        public List<Site> SavedSites { get; set; } = [];
    }
}
