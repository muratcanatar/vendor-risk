namespace VendorRiskScoring.Api.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
