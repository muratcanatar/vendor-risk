using VendorRiskScoring.Api.Models;

namespace VendorRiskScoring.Api.Interfaces;

public interface IRuleEngineService
{
    RiskAssessment EvaluateVendor(VendorProfile vendor);
}
