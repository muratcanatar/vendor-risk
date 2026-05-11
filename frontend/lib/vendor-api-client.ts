import { CompareResponse, CompareVendor, CreateVendorRequest, CreatedVendor, RiskResponse } from "../types/vendor";

class VendorApiClient {
  async createVendor(request: CreateVendorRequest): Promise<CreatedVendor> {
    return this.requestJson<CreatedVendor>("/api/vendor", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(request)
    });
  }

  async getRisk(vendorId: number): Promise<RiskResponse> {
    return this.requestJson<RiskResponse>(`/api/vendor/${vendorId}/risk`);
  }

  async compareVendors(ids: number[]): Promise<CompareResponse> {
    const query = ids.map((id) => `ids=${encodeURIComponent(id)}`).join("&");
    const raw = await this.requestJson<{
      comparedVendors: number;
      comparedAtUtc: string;
      highestRiskVendor: Record<string, unknown>;
      vendors: Record<string, unknown>[];
    }>(`/api/vendor/dashboard/compare?${query}`);

    return {
      comparedVendors: raw.comparedVendors,
      comparedAtUtc: raw.comparedAtUtc,
      highestRiskVendor: raw.highestRiskVendor,
      vendors: raw.vendors.map(this.mapCompareVendor)
    };
  }

  private mapCompareVendor(row: Record<string, unknown>): CompareVendor {
    return {
      id: Number(row.id ?? 0),
      name: String(row.name ?? ""),
      financialHealth: Number(row.financialHealth ?? 0),
      slaUptime: Number(row.slaUptime ?? 0),
      majorIncidents: Number(row.majorIncidents ?? 0),
      hasIso27001: Boolean(row.hasIso27001 ?? false),
      riskScore: Number(row.riskScore ?? 0),
      riskLevel: String(row.riskLevel ?? ""),
      reason: String(row.reason ?? "")
    };
  }

  private async requestJson<T>(url: string, options?: RequestInit): Promise<T> {
    const response = await fetch(url, options);
    const body = await response.json();

    if (!response.ok) {
      const message =
        typeof body === "string"
          ? body
          : typeof body?.message === "string"
            ? body.message
            : JSON.stringify(body);
      throw new Error(message);
    }

    return body as T;
  }
}

export const vendorApiClient = new VendorApiClient();
