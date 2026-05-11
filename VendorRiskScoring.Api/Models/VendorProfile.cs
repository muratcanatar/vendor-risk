using System.ComponentModel.DataAnnotations;

namespace VendorRiskScoring.Api.Models;

public class VendorProfile
{
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [Range(0, 100)]
    public int FinancialHealth { get; set; }
    [Range(0, 100)]
    public int SlaUptime { get; set; }
    [Range(0, int.MaxValue)]
    public int MajorIncidents { get; set; }
    public List<string> SecurityCerts { get; set; } = new();
    [Required]
    public VendorDocuments Documents { get; set; } = new();
}
