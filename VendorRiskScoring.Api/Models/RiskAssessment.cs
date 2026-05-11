namespace VendorRiskScoring.Api.Models;

public class RiskAssessment
{
    public int Id { get; set; }
    public int VendorId { get; set; }
    public double RiskScore { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    
    public VendorProfile Vendor { get; set; } = null!;
}
