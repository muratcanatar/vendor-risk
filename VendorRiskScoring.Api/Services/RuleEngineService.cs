using System.Text.Json;
using VendorRiskScoring.Api.Interfaces;
using VendorRiskScoring.Api.Models;

namespace VendorRiskScoring.Api.Services;

public class RuleEngineService : IRuleEngineService
{
    private readonly ILogger<RuleEngineService> _logger;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly RiskFactorMatrix _matrix;

    public RuleEngineService(ILogger<RuleEngineService> logger, IDateTimeProvider dateTimeProvider, IWebHostEnvironment env)
    {
        _logger = logger;
        _dateTimeProvider = dateTimeProvider;
        _matrix = LoadRiskFactorMatrix(env.ContentRootPath, logger);
    }

    public RiskAssessment EvaluateVendor(VendorProfile vendor)
    {
        vendor.SecurityCerts ??= new List<string>();
        vendor.Documents ??= new VendorDocuments();

        var reasons = new List<string>();
        double financialRisk = 0;
        double operationalRisk = 0;
        double securityComplianceRisk = 0;

        // Financial Rules
        if (vendor.FinancialHealth < 50)
        {
            financialRisk += ApplySimilarityBoost(_matrix.FinancialRisk, "lowCashFlow", 0.8);
            reasons.Add("FinancialHealth < 50");
        }
        else if (vendor.FinancialHealth <= 80)
        {
            financialRisk += 0.45;
            reasons.Add("FinancialHealth between 50-80");
        }
        else
        {
            financialRisk += 0.15;
            reasons.Add("FinancialHealth > 80 lowers risk");
        }

        // Operational Rules
        if (vendor.SlaUptime < 95)
        {
            operationalRisk += ApplySimilarityBoost(_matrix.OperationalRisk, "slaDrop", 0.7);
            reasons.Add("SLA < 95%");
        }
        else
        {
            operationalRisk += 0.2;
            reasons.Add("SLA >= 95%");
        }

        if (vendor.MajorIncidents > 0)
        {
            var incidentRisk = Math.Min(0.2 * vendor.MajorIncidents, 0.5);
            operationalRisk += ApplySimilarityBoost(_matrix.OperationalRisk, "majorIncident", incidentRisk);
            reasons.Add($"{vendor.MajorIncidents} major incidents");
        }

        // Security & Compliance Rules (combined dimension per formula)
        if (!vendor.SecurityCerts.Contains("ISO27001", StringComparer.OrdinalIgnoreCase))
        {
            securityComplianceRisk += ApplySimilarityBoost(_matrix.SecurityRisk, "missingISO27001", 0.6);
            reasons.Add("Missing ISO27001");
        }

        if (!vendor.Documents.PrivacyPolicyValid)
        {
            securityComplianceRisk += ApplySimilarityBoost(_matrix.ComplianceRisk, "expiredPrivacyPolicy", 0.4);
            reasons.Add("Privacy policy expired");
        }

        if (!vendor.Documents.PentestReportValid)
        {
            securityComplianceRisk += ApplySimilarityBoost(_matrix.SecurityRisk, "failedPenTest", 0.9);
            reasons.Add("Failed penetration test");
        }

        if (!vendor.Documents.ContractValid)
        {
            securityComplianceRisk += ApplySimilarityBoost(_matrix.ComplianceRisk, "expiredContract", 0.35);
            reasons.Add("Contract expired/invalid");
        }

        var seasonalAdjustment = GetSeasonalAdjustment(vendor);
        if (seasonalAdjustment > 0)
        {
            operationalRisk = Math.Min(1.0, operationalRisk + seasonalAdjustment);
            reasons.Add($"Seasonal adjustment +{seasonalAdjustment:0.00}");
        }

        financialRisk = Math.Min(financialRisk, 1.0);
        operationalRisk = Math.Min(operationalRisk, 1.0);
        securityComplianceRisk = Math.Min(securityComplianceRisk, 1.0);

        double finalScore = (financialRisk * 0.4) + (operationalRisk * 0.3) + (securityComplianceRisk * 0.3);

        string riskLevel = finalScore switch
        {
            >= 0.75 => RiskLevels.Critical,
            >= 0.50 => RiskLevels.High,
            >= 0.25 => RiskLevels.Medium,
            _ => RiskLevels.Low
        };

        return new RiskAssessment
        {
            VendorId = vendor.Id,
            Vendor = vendor,
            RiskScore = Math.Round(finalScore, 2),
            RiskLevel = riskLevel,
            Reason = string.Join(" + ", reasons.Distinct())
        };
    }

    private static double ApplySimilarityBoost(Dictionary<string, Dictionary<string, double>> category, string key, double baseImpact)
    {
        if (!category.TryGetValue(key, out var relatedRisks) || relatedRisks.Count == 0)
        {
            return baseImpact;
        }

        var averageSimilarity = relatedRisks.Values.Average();
        return baseImpact + (averageSimilarity * 0.15);
    }

    private double GetSeasonalAdjustment(VendorProfile vendor)
    {
        var seasonalKeywords = new[] { "logistics", "transport", "freight", "warehousing", "cargo" };
        var isSeasonalDomain = seasonalKeywords.Any(keyword =>
            vendor.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        if (!isSeasonalDomain)
        {
            return 0;
        }

        var month = _dateTimeProvider.UtcNow.Month;
        var isPeakSeason = month is 11 or 12;
        return isPeakSeason ? 0.08 : 0;
    }

    private static RiskFactorMatrix LoadRiskFactorMatrix(string contentRootPath, ILogger logger)
    {
        var matrixPath = Path.Combine(contentRootPath, "SeedData", "RiskFactorMatrix.json");

        if (!File.Exists(matrixPath))
        {
            logger.LogWarning("RiskFactorMatrix.json not found at {MatrixPath}. Falling back to empty matrix.", matrixPath);
            return new RiskFactorMatrix();
        }

        var matrixJson = File.ReadAllText(matrixPath);
        var matrix = JsonSerializer.Deserialize<RiskFactorMatrix>(matrixJson, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (matrix is null)
        {
            logger.LogWarning("RiskFactorMatrix.json could not be deserialized. Falling back to empty matrix.");
            return new RiskFactorMatrix();
        }

        return matrix;
    }
}
