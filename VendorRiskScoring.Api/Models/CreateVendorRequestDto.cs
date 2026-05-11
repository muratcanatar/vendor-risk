namespace VendorRiskScoring.Api.Models;

public sealed class CreateVendorRequestDto
{
    public string Name { get; set; } = string.Empty;
    public int FinancialHealth { get; set; }
    public int SlaUptime { get; set; }
    public int MajorIncidents { get; set; }
    public List<string> SecurityCerts { get; set; } = new();
    public Dictionary<string, bool> Documents { get; set; } = new();
}
