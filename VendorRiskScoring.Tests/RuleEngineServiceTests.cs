using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Moq;
using VendorRiskScoring.Api.Models;
using VendorRiskScoring.Api.Interfaces;
using VendorRiskScoring.Api.Services;
using Xunit;

namespace VendorRiskScoring.Tests;

public class RuleEngineServiceTests
{
    private readonly RuleEngineService _service;

    public RuleEngineServiceTests()
    {
        var logger = new Mock<ILogger<RuleEngineService>>();
        var dateTimeProvider = new Mock<IDateTimeProvider>();
        var env = new Mock<IWebHostEnvironment>();

        dateTimeProvider.Setup(x => x.UtcNow).Returns(new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc));
        env.Setup(x => x.ContentRootPath).Returns(
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../VendorRiskScoring.Api")));

        _service = new RuleEngineService(logger.Object, dateTimeProvider.Object, env.Object);
    }

    [Fact]
    public void EvaluateVendor_WhenHighRisk_ReturnsCriticalWithReasons()
    {
        // Arrange
        var vendor = new VendorProfile
        {
            Id = 1,
            Name = "Bad Vendor",
            FinancialHealth = 30, // < 50 => 0.8
            SlaUptime = 90, // < 95 => 0.7
            MajorIncidents = 3, // => 0.5 (max capped at 0.5 for incidents? Wait, operational += 0.7 for SLA + 0.5 for incidents = 1.2 => capped at 1.0)
            SecurityCerts = new System.Collections.Generic.List<string>(), // missing ISO => 0.6
            Documents = new VendorDocuments
            {
                ContractValid = true,
                PrivacyPolicyValid = false, // => 0.4
                PentestReportValid = false // => 0.9. Total security = 1.9 => capped at 1.0
            }
        };

        // Act
        var result = _service.EvaluateVendor(vendor);

        // Assert
        // financial = 0.8 * 0.4 = 0.32
        // operational = 1.0 * 0.3 = 0.3
        // security = 1.0 * 0.3 = 0.3
        // Total = 0.92 => Critical
        Assert.Equal("Critical", result.RiskLevel);
        Assert.True(result.RiskScore >= 0.9);
        Assert.Contains("FinancialHealth < 50", result.Reason);
        Assert.Contains("SLA < 95%", result.Reason);
        Assert.Contains("Missing ISO27001", result.Reason);
    }

    [Fact]
    public void EvaluateVendor_TechPlusExample_ReturnsHighRiskWithExplainability()
    {
        // Arrange
        var vendor = new VendorProfile
        {
            Id = 42,
            Name = "TechPlus Solutions",
            FinancialHealth = 78,
            SlaUptime = 93,
            MajorIncidents = 1,
            SecurityCerts = new System.Collections.Generic.List<string> { "ISO27001" },
            Documents = new VendorDocuments
            {
                ContractValid = true,
                PrivacyPolicyValid = false,
                PentestReportValid = true
            }
        };

        // Act
        var result = _service.EvaluateVendor(vendor);

        // Assert
        // Expected from my algorithm:
        // Financial: 78 => 0.4
        // Operational: SLA < 95 => 0.7, 1 incident => 0.2 => total 0.9
        // Security: ISO exists => 0, Privacy invalid => 0.4, Pentest valid => 0 => total 0.4
        // final score: 0.4*0.4(0.16) + 0.9*0.3(0.27) + 0.4*0.3(0.12) = 0.55 => High
        Assert.Equal("High", result.RiskLevel);
        Assert.InRange(result.RiskScore, 0.50, 0.74);
        Assert.Contains("Privacy policy expired", result.Reason);
        Assert.Contains("SLA < 95%", result.Reason);
    }

    [Fact]
    public void EvaluateVendor_WhenContractInvalid_IncludesContractReason()
    {
        // Arrange
        var vendor = new VendorProfile
        {
            Id = 99,
            Name = "Compliance Drift Inc",
            FinancialHealth = 85,
            SlaUptime = 96,
            MajorIncidents = 0,
            SecurityCerts = new System.Collections.Generic.List<string> { "ISO27001" },
            Documents = new VendorDocuments
            {
                ContractValid = false,
                PrivacyPolicyValid = true,
                PentestReportValid = true
            }
        };

        // Act
        var result = _service.EvaluateVendor(vendor);

        // Assert
        Assert.Contains("Contract expired/invalid", result.Reason);
        Assert.True(result.RiskScore > 0);
    }

    [Fact]
    public void EvaluateVendor_WhenLogisticsInPeakSeason_AddsSeasonalAdjustmentReason()
    {
        // Arrange
        var vendor = new VendorProfile
        {
            Id = 100,
            Name = "NovaLog Logistics",
            FinancialHealth = 80,
            SlaUptime = 96,
            MajorIncidents = 0,
            SecurityCerts = new System.Collections.Generic.List<string> { "ISO27001" },
            Documents = new VendorDocuments
            {
                ContractValid = true,
                PrivacyPolicyValid = true,
                PentestReportValid = true
            }
        };

        // Act
        var result = _service.EvaluateVendor(vendor);

        // Assert
        Assert.Contains("Seasonal adjustment", result.Reason);
    }
}
