namespace SEIIICodeTest.API.Domain.Models
{
    public class CbsaRanking
    {
        public Guid Id { get; set; }
        public string CbsaCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Rank { get; set; }
        public long YoyChange { get; set; }
        public double PercentChange { get; set; }
    }
}
