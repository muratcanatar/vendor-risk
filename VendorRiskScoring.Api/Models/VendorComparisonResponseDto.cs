namespace VendorRiskScoring.Api.Models;

public sealed class VendorComparisonResponseDto
{
    public int ComparedVendors { get; set; }
    public DateTime ComparedAtUtc { get; set; }
    public Dictionary<string, object?> HighestRiskVendor { get; set; } = new();
    public List<Dictionary<string, object?>> Vendors { get; set; } = new();
}
