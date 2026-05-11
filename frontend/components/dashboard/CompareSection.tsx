import DataTable, { DataTableColumn } from "../DataTable";
import { CompareResponse, CompareVendor } from "../../types/vendor";

const compareColumns: DataTableColumn<CompareVendor>[] = [
  {
    key: "vendor",
    header: "Vendor",
    render: (row) => `${row.name} (#${row.id})`
  },
  {
    key: "financialHealth",
    header: "Financial",
    render: (row) => row.financialHealth
  },
  {
    key: "sla",
    header: "SLA",
    render: (row) => `${row.slaUptime}%`
  },
  {
    key: "incidents",
    header: "Incidents",
    render: (row) => row.majorIncidents
  },
  {
    key: "iso",
    header: "ISO27001",
    render: (row) => (row.hasIso27001 ? "Yes" : "No")
  },
  {
    key: "riskScore",
    header: "Risk Score",
    render: (row) => row.riskScore.toFixed(2)
  },
  {
    key: "riskLevel",
    header: "Risk Level",
    render: (row) => row.riskLevel
  },
  {
    key: "reason",
    header: "Reason",
    render: (row) => row.reason
  }
];

type CompareSectionProps = {
  compareIds: string;
  onCompareIdsChange: (value: string) => void;
  onCompare: () => Promise<void>;
  compareResult: CompareResponse | null;
};

export default function CompareSection({
  compareIds,
  onCompareIdsChange,
  onCompare,
  compareResult
}: CompareSectionProps) {
  return (
    <section className="panel">
      <h2>Compare Vendors</h2>
      <div className="row">
        <label>
          Ids
          <input value={compareIds} onChange={(e) => onCompareIdsChange(e.target.value)} />
        </label>
        <button type="button" onClick={onCompare}>
          Compare
        </button>
      </div>
      <pre>{JSON.stringify(compareResult, null, 2) || "No comparison yet."}</pre>

      <DataTable columns={compareColumns} rows={compareResult?.vendors ?? []} emptyMessage="No comparison rows yet." />
    </section>
  );
}
