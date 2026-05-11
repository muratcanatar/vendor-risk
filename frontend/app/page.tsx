"use client";

import CompareSection from "../components/dashboard/CompareSection";
import CreateVendorSection from "../components/dashboard/CreateVendorSection";
import RiskSection from "../components/dashboard/RiskSection";
import { useVendorDashboard } from "../hooks/use-vendor-dashboard";

export default function HomePage() {
  const {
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
  } = useVendorDashboard();

  return (
    <main className="container">
      <section className="panel">
        <h1>Vendor Risk Dashboard</h1>
      </section>

      <CreateVendorSection
        form={form}
        onFormChange={setForm}
        onSubmit={handleCreate}
        onLoadSample={resetFormToSample}
        lastCreate={lastCreate}
      />

      <RiskSection
        riskVendorId={riskVendorId}
        onRiskVendorIdChange={setRiskVendorId}
        onGetRisk={getRisk}
        riskResult={riskResult}
        riskReasons={riskReasons}
      />

      <CompareSection
        compareIds={compareIds}
        onCompareIdsChange={setCompareIds}
        onCompare={compareVendors}
        compareResult={compareResult}
      />

      {error ? (
        <section className="panel">
          <h2>Error</h2>
          <pre>{error}</pre>
        </section>
      ) : null}
    </main>
  );
}
