using System.Text.Json;
using VendorRiskScoring.Api.Interfaces;
using VendorRiskScoring.Api.Models;

namespace VendorRiskScoring.Api.Data;

public static class DataSeeder
{
    public static void SeedVendors(VendorDbContext context, IRuleEngineService ruleEngine)
    {
        if (!context.Vendors.Any())
        {
            var seedDataPath = Path.Combine(Directory.GetCurrentDirectory(), "SeedData", "SampleVendorData.json");
            if (File.Exists(seedDataPath))
            {
                var jsonData = File.ReadAllText(seedDataPath);
                var vendorData = JsonSerializer.Deserialize<VendorDataWrapper>(jsonData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (vendorData?.Vendors != null && vendorData.Vendors.Any())
                {
                    foreach (var vendor in vendorData.Vendors)
                    {
                        vendor.Id = 0; // Let DB generate ID
                        context.Vendors.Add(vendor);
                    }
                    context.SaveChanges(); // Save to get generated IDs

                    // Generate risk assessments
                    foreach (var vendor in context.Vendors.ToList())
                    {
                        var assessment = ruleEngine.EvaluateVendor(vendor);
                        context.RiskAssessments.Add(assessment);
                    }
                    context.SaveChanges();
                }
            }
        }
    }

    private class VendorDataWrapper
    {
        public List<VendorProfile> Vendors { get; set; } = new();
    }
}
