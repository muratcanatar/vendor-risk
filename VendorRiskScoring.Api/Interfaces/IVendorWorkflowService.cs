using VendorRiskScoring.Api.Models;

namespace VendorRiskScoring.Api.Interfaces;

public interface IVendorWorkflowService
{
    Task<VendorProfile> CreateVendorAsync(CreateVendorRequestDto request, CancellationToken cancellationToken);
    Task<RiskResponseDto?> GetRiskAsync(int vendorId, CancellationToken cancellationToken);
    Task<VendorComparisonResponseDto?> CompareVendorsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
}
