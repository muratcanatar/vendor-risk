namespace VendorRiskScoring.Api.Models;

public sealed class RiskResponseDto
{
    public double RiskScore { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}
