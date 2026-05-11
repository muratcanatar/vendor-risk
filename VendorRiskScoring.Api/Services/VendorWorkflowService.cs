using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using VendorRiskScoring.Api.Data;
using VendorRiskScoring.Api.Interfaces;
using VendorRiskScoring.Api.Models;

namespace VendorRiskScoring.Api.Services;

public class VendorWorkflowService : IVendorWorkflowService
{
    private const int CacheMinutes = 20;
    private readonly VendorDbContext _context;
    private readonly IRuleEngineService _ruleEngine;
    private readonly IDistributedCache _cache;
    private readonly ILogger<VendorWorkflowService> _logger;

    public VendorWorkflowService(
        VendorDbContext context,
        IRuleEngineService ruleEngine,
        IDistributedCache cache,
        ILogger<VendorWorkflowService> logger)
    {
        _context = context;
        _ruleEngine = ruleEngine;
        _cache = cache;
        _logger = logger;
    }

    public async Task<VendorProfile> CreateVendorAsync(CreateVendorRequestDto request, CancellationToken cancellationToken)
    {
        var vendor = MapToVendorProfile(request);

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync(cancellationToken);

        var assessment = _ruleEngine.EvaluateVendor(vendor);
        _context.RiskAssessments.Add(assessment);
        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        await SetRiskCacheAsync(vendor.Id, assessment, cancellationToken);
        return vendor;
    }

    public async Task<RiskResponseDto?> GetRiskAsync(int vendorId, CancellationToken cancellationToken)
    {
        var cachedAssessment = await GetCachedRiskAssessmentAsync(vendorId, cancellationToken);
        if (cachedAssessment is not null)
        {
            _logger.LogInformation("Returning cached risk assessment for vendor {VendorId}", vendorId);
            return MapToRiskResponse(cachedAssessment);
        }

        var assessment = await _context.RiskAssessments
            .Include(r => r.Vendor)
            .FirstOrDefaultAsync(r => r.VendorId == vendorId, cancellationToken);

        if (assessment is null)
        {
            var vendor = await _context.Vendors.FindAsync(new object[] { vendorId }, cancellationToken);
            if (vendor is null)
            {
                return null;
            }

            assessment = _ruleEngine.EvaluateVendor(vendor);
            _context.RiskAssessments.Add(assessment);
            await _context.SaveChangesAsync(cancellationToken);
        }

        await SetRiskCacheAsync(vendorId, assessment, cancellationToken);
        return MapToRiskResponse(assessment);
    }

    public async Task<VendorComparisonResponseDto?> CompareVendorsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var vendorIds = ids.Distinct().ToList();
        var vendors = await _context.Vendors
            .Where(v => vendorIds.Contains(v.Id))
            .ToListAsync(cancellationToken);

        if (vendors.Count == 0)
        {
            return null;
        }

        var comparisonItems = new List<VendorComparisonItem>();

        foreach (var vendor in vendors)
        {
            var assessment = await _context.RiskAssessments
                .FirstOrDefaultAsync(r => r.VendorId == vendor.Id, cancellationToken);

            if (assessment is null)
            {
                assessment = _ruleEngine.EvaluateVendor(vendor);
                _context.RiskAssessments.Add(assessment);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await SetRiskCacheAsync(vendor.Id, assessment, cancellationToken);

            comparisonItems.Add(new VendorComparisonItem(
                vendor.Id,
                vendor.Name,
                vendor.FinancialHealth,
                vendor.SlaUptime,
                vendor.MajorIncidents,
                vendor.SecurityCerts.Contains("ISO27001", StringComparer.OrdinalIgnoreCase),
                assessment.RiskScore,
                assessment.RiskLevel,
                assessment.Reason));
        }

        var highestRiskVendor = comparisonItems.OrderByDescending(item => item.RiskScore).First();

        return new VendorComparisonResponseDto
        {
            ComparedVendors = comparisonItems.Count,
            ComparedAtUtc = DateTime.UtcNow,
            HighestRiskVendor = ToMap(highestRiskVendor),
            Vendors = comparisonItems.Select(ToMap).ToList()
        };
    }

    private async Task<RiskAssessment?> GetCachedRiskAssessmentAsync(int vendorId, CancellationToken cancellationToken)
    {
        var cached = await _cache.GetStringAsync(GetRiskCacheKey(vendorId), cancellationToken);
        if (string.IsNullOrWhiteSpace(cached))
        {
            return null;
        }

        return JsonSerializer.Deserialize<RiskAssessment>(cached);
    }

    private async Task SetRiskCacheAsync(int vendorId, RiskAssessment assessment, CancellationToken cancellationToken)
    {
        var serialized = JsonSerializer.Serialize(assessment);
        await _cache.SetStringAsync(
            GetRiskCacheKey(vendorId),
            serialized,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheMinutes)
            },
            cancellationToken);
    }

    private static RiskResponseDto MapToRiskResponse(RiskAssessment assessment) =>
        new()
        {
            RiskScore = assessment.RiskScore,
            RiskLevel = assessment.RiskLevel,
            Reason = assessment.Reason
        };

    private static VendorProfile MapToVendorProfile(CreateVendorRequestDto request) =>
        new()
        {
            Name = request.Name,
            FinancialHealth = request.FinancialHealth,
            SlaUptime = request.SlaUptime,
            MajorIncidents = request.MajorIncidents,
            SecurityCerts = request.SecurityCerts,
            Documents = new VendorDocuments
            {
                ContractValid = request.Documents.GetValueOrDefault("contractValid"),
                PrivacyPolicyValid = request.Documents.GetValueOrDefault("privacyPolicyValid"),
                PentestReportValid = request.Documents.GetValueOrDefault("pentestReportValid")
            }
        };

    private static Dictionary<string, object?> ToMap(VendorComparisonItem item) =>
        new()
        {
            ["id"] = item.Id,
            ["name"] = item.Name,
            ["financialHealth"] = item.FinancialHealth,
            ["slaUptime"] = item.SlaUptime,
            ["majorIncidents"] = item.MajorIncidents,
            ["hasIso27001"] = item.HasIso27001,
            ["riskScore"] = item.RiskScore,
            ["riskLevel"] = item.RiskLevel,
            ["reason"] = item.Reason
        };

    private static string GetRiskCacheKey(int vendorId) => $"risk:vendor:{vendorId}";

    private sealed record VendorComparisonItem(
        int Id,
        string Name,
        int FinancialHealth,
        int SlaUptime,
        int MajorIncidents,
        bool HasIso27001,
        double RiskScore,
        string RiskLevel,
        string Reason);
}
