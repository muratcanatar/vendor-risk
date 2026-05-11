using VendorRiskScoring.Api.Interfaces;

namespace VendorRiskScoring.Api.Services;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
