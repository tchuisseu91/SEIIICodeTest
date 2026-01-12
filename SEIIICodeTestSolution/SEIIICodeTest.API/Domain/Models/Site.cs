namespace SEIIICodeTest.API.Domain.Models
{
    public class Site
    {
        public Guid SiteId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CbsaCode { get; set; } = string.Empty;
        public string Notes { get; set; }
    }
}
