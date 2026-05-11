export type CreateVendorRequest = {
  name: string;
  financialHealth: number;
  slaUptime: number;
  majorIncidents: number;
  securityCerts: string[];
  documents: {
    contractValid: boolean;
    privacyPolicyValid: boolean;
    pentestReportValid: boolean;
  };
};

export type CreatedVendor = {
  id: number;
  name: string;
  financialHealth: number;
  slaUptime: number;
  majorIncidents: number;
  securityCerts: string[];
  documents: {
    contractValid: boolean;
    privacyPolicyValid: boolean;
    pentestReportValid: boolean;
  };
};

export type RiskResponse = {
  riskScore: number;
  riskLevel: string;
  reason: string;
};

export type CompareVendor = {
  id: number;
  name: string;
  financialHealth: number;
  slaUptime: number;
  majorIncidents: number;
  hasIso27001: boolean;
  riskScore: number;
  riskLevel: string;
  reason: string;
};

export type CompareResponse = {
  comparedVendors: number;
  comparedAtUtc: string;
  highestRiskVendor: Record<string, unknown>;
  vendors: CompareVendor[];
};

export const sampleVendorRequest: CreateVendorRequest = {
  name: "TechPlus Solutions",
  financialHealth: 78,
  slaUptime: 93,
  majorIncidents: 1,
  securityCerts: ["ISO27001"],
  documents: {
    contractValid: true,
    privacyPolicyValid: false,
    pentestReportValid: true
  }
};
