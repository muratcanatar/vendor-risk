"use client";

import { FormEvent, useMemo, useState } from "react";
import { vendorApiClient } from "../lib/vendor-api-client";
import { CompareResponse, CreateVendorRequest, CreatedVendor, RiskResponse, sampleVendorRequest } from "../types/vendor";

export function useVendorDashboard() {
  const [form, setForm] = useState<CreateVendorRequest>(sampleVendorRequest);
  const [lastCreate, setLastCreate] = useState<CreatedVendor | null>(null);
  const [riskVendorId, setRiskVendorId] = useState("1");
  const [riskResult, setRiskResult] = useState<RiskResponse | null>(null);
  const [compareIds, setCompareIds] = useState("1,2,3");
  const [compareResult, setCompareResult] = useState<CompareResponse | null>(null);
  const [error, setError] = useState<string | null>(null);

  const riskReasons = useMemo(() => {
    if (!riskResult?.reason) {
      return [];
    }

    return riskResult.reason
      .split("+")
      .map((item) => item.trim())
      .filter(Boolean);
  }, [riskResult]);

  async function handleCreate(event: FormEvent) {
    event.preventDefault();
    setError(null);

    try {
      const createdVendor = await vendorApiClient.createVendor(form);
      setLastCreate(createdVendor);
      setRiskVendorId(String(createdVendor.id));
    } catch (createError) {
      setError(String(createError));
    }
  }

  async function getRisk() {
    setError(null);
    setRiskResult(null);

    try {
      const result = await vendorApiClient.getRisk(Number(riskVendorId));
      setRiskResult(result);
    } catch (riskError) {
      setError(String(riskError));
    }
  }

  async function compareVendors() {
    setError(null);
    setCompareResult(null);

    const ids = compareIds
      .split(",")
      .map((item) => Number(item.trim()))
      .filter((id) => !Number.isNaN(id));

    try {
      const result = await vendorApiClient.compareVendors(ids);
      setCompareResult(result);
    } catch (compareError) {
      setError(String(compareError));
    }
  }

  function resetFormToSample() {
    setForm(sampleVendorRequest);
  }

  return {
    form,
    setForm,
    lastCreate,
    riskVendorId,
    setRiskVendorId,
    riskResult,
    compareIds,
    setCompareIds,
    compareResult,
    error,
    riskReasons,
    handleCreate,
    getRisk,
    compareVendors,
    resetFormToSample
  };
}
