import ListItem from "../ListItem";
import { RiskResponse } from "../../types/vendor";

type RiskSectionProps = {
  riskVendorId: string;
  onRiskVendorIdChange: (value: string) => void;
  onGetRisk: () => Promise<void>;
  riskResult: RiskResponse | null;
  riskReasons: string[];
};

export default function RiskSection({
  riskVendorId,
  onRiskVendorIdChange,
  onGetRisk,
  riskResult,
  riskReasons
}: RiskSectionProps) {
  return (
    <section className="panel">
      <h2>Get Risk</h2>
      <div className="row">
        <label>
          Vendor Id
          <input value={riskVendorId} onChange={(e) => onRiskVendorIdChange(e.target.value)} />
        </label>
        <button type="button" onClick={onGetRisk}>
          Get Risk
        </button>
      </div>

      <pre>{JSON.stringify(riskResult, null, 2) || "No risk request yet."}</pre>

      <ul className="list">
        {riskReasons.map((reason, index) => (
          <ListItem
            key={`${reason}-${index}`}
            title={`Reason ${index + 1}`}
            subtitle={reason}
            badge={riskResult?.riskLevel}
          />
        ))}
      </ul>
    </section>
  );
}
