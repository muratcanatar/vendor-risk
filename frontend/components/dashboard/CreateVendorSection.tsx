import { FormEvent } from "react";
import { CreateVendorRequest } from "../../types/vendor";

type CreateVendorSectionProps = {
  form: CreateVendorRequest;
  onFormChange: (next: CreateVendorRequest) => void;
  onSubmit: (event: FormEvent) => void;
  onLoadSample: () => void;
  lastCreate: unknown;
};

export default function CreateVendorSection({
  form,
  onFormChange,
  onSubmit,
  onLoadSample,
  lastCreate
}: CreateVendorSectionProps) {
  return (
    <section className="panel">
      <h2>Create Vendor</h2>
      <form onSubmit={onSubmit} className="grid">
        <div className="grid-2">
          <label>
            Name
            <input value={form.name} onChange={(e) => onFormChange({ ...form, name: e.target.value })} />
          </label>
          <label>
            Financial Health
            <input
              type="number"
              min={0}
              max={100}
              value={form.financialHealth}
              onChange={(e) => onFormChange({ ...form, financialHealth: Number(e.target.value) })}
            />
          </label>
          <label>
            SLA Uptime
            <input
              type="number"
              min={0}
              max={100}
              value={form.slaUptime}
              onChange={(e) => onFormChange({ ...form, slaUptime: Number(e.target.value) })}
            />
          </label>
          <label>
            Major Incidents
            <input
              type="number"
              min={0}
              value={form.majorIncidents}
              onChange={(e) => onFormChange({ ...form, majorIncidents: Number(e.target.value) })}
            />
          </label>
          <label>
            Security Certs (comma-separated)
            <input
              value={form.securityCerts.join(",")}
              onChange={(e) =>
                onFormChange({
                  ...form,
                  securityCerts: e.target.value
                    .split(",")
                    .map((item) => item.trim())
                    .filter(Boolean)
                })
              }
            />
          </label>
          <label>
            Contract Valid
            <select
              value={String(form.documents.contractValid)}
              onChange={(e) =>
                onFormChange({
                  ...form,
                  documents: { ...form.documents, contractValid: e.target.value === "true" }
                })
              }
            >
              <option value="true">true</option>
              <option value="false">false</option>
            </select>
          </label>
          <label>
            Privacy Policy Valid
            <select
              value={String(form.documents.privacyPolicyValid)}
              onChange={(e) =>
                onFormChange({
                  ...form,
                  documents: { ...form.documents, privacyPolicyValid: e.target.value === "true" }
                })
              }
            >
              <option value="true">true</option>
              <option value="false">false</option>
            </select>
          </label>
          <label>
            Pentest Report Valid
            <select
              value={String(form.documents.pentestReportValid)}
              onChange={(e) =>
                onFormChange({
                  ...form,
                  documents: { ...form.documents, pentestReportValid: e.target.value === "true" }
                })
              }
            >
              <option value="true">true</option>
              <option value="false">false</option>
            </select>
          </label>
        </div>
        <div className="row">
          <button type="submit">Create</button>
          <button type="button" className="secondary" onClick={onLoadSample}>
            Load Sample
          </button>
        </div>
      </form>
      <pre>{JSON.stringify(lastCreate, null, 2) || "No create request yet."}</pre>
    </section>
  );
}
