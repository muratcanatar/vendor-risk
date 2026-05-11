# Vendor Risk Scoring Engine (Kural Tabanli)

Bu proje, vendor (tedarikci) riskini aciklanabilir ve tutarli sekilde hesaplayan bir sistemdir.  
Skorlama, finansal, operasyonel ve guvenlik/uyumluluk alanlarina gore yapilir.

## Neler Var?

- .NET 8 Web API (backend)
- Next.js (frontend)
- PostgreSQL (kalici veri tabani)
- Redis (cache)
- Serilog (loglama)
- Docker Compose ile tek komut calistirma

## Hizli Baslangic

Gereksinimler:
- Docker
- Docker Compose

Calistirma:

```bash
cd VendorRiskScoring
docker compose up --build
```

Servis adresleri:
- UI: `http://localhost:8081`
- API: `http://localhost:8082`
- Swagger: `http://localhost:8082/swagger`
- PostgreSQL: `localhost:5432`
- Redis: `localhost:6379`

## Mimari Ozet

Proje katmanli bir yapiyla kuruldu:

- **Controller katmani:** HTTP isteklerini alir, validasyon yapar, workflow servisine delege eder.
- **Workflow katmani:** Is akislarini yonetir (vendor olusturma, risk alma, compare).
- **Rule Engine katmani:** Kural tabanli risk skorunu hesaplar.
- **Data katmani:** EF Core DbContext + migration + seed islemleri.
- **Frontend katmani:** API client + hook + reusable component ayirimi.

DI (Dependency Injection) kullanimi `Program.cs` icinde merkezilesmistir.

## API Uclari

### 1) Vendor Olusturma

`POST /api/vendor`

Ornek istek:

```json
{
  "name": "TechPlus Solutions",
  "financialHealth": 78,
  "slaUptime": 93,
  "majorIncidents": 1,
  "securityCerts": ["ISO27001"],
  "documents": {
    "contractValid": true,
    "privacyPolicyValid": false,
    "pentestReportValid": true
  }
}
```

### 2) Vendor Risk Getirme

`GET /api/vendor/{id}/risk`

Ornek cevap:

```json
{
  "riskScore": 0.67,
  "riskLevel": "High",
  "reason": "FinancialHealth between 50-80 + SLA < 95% + 1 major incidents + Privacy policy expired"
}
```

### 3) Vendor Karsilastirma

`GET /api/vendor/dashboard/compare?ids=1&ids=2&ids=3`

Bu endpoint:
- karsilastirilan vendor sayisini,
- en yuksek riskli vendoru,
- tum vendorlarin karsilastirma satirlarini dondurur.

## Skorlama Mantigi

Formul:

```text
FinalScore =
  (FinancialRisk * 0.4) +
  (OperationalRisk * 0.3) +
  (SecurityComplianceRisk * 0.3)
```

Ek olarak `RiskFactorMatrix.json` aktif kullanilir:
- SLA dususu, ISO eksigi, privacy policy suresi gibi risk maddeleri,
- benzer risklerle iliski katsayilarina gore boost edilir.

Sistem her skor icin insan okunur `reason` uretir.

## Seed Data

Projede case dokumanindaki datasetler bulunur:

- `VendorRiskScoring.Api/SeedData/SampleVendorData.json`
- `VendorRiskScoring.Api/SeedData/RiskFactorMatrix.json`

Uygulama acilisinda vendor tablosu bossa:
1. Ornek vendorlar eklenir
2. Risk assessment kayitlari hesaplanir

## Bonus Ozellikler

- Redis cache (`GET /api/vendor/{id}/risk` icin)
- Vendor comparison dashboard endpoint
- Mevsimsel risk duzeltmesi (lojistik/transport alanlari icin)

## Frontend Yapisinin Ozeti

Frontend tarafinda temiz yapi icin su ayrim yapildi:

- `types/` -> veri tipleri
- `lib/` -> API client
- `hooks/` -> state ve is akis yonetimi
- `components/` -> reusable UI parcalari

Bu ayrim kod okunabilirligini ve bakimi kolaylastirir.

## Test ve Kalite

- Unit testler: `VendorRiskScoring.Tests/RuleEngineServiceTests.cs`
- Serilog aktif (console + JSON file sink)
- Swagger ile endpoint dokumantasyonu hazir

## Acceptance Criteria Karsiligi

- Vendor database includes financial, operational, security fields: **Saglandi**
- Rule-based scoring engine (`RuleEngineService`): **Saglandi**
- Human-readable explanation (`reason`): **Saglandi**
- Interface-based architecture for testability: **Saglandi**
- Serilog logging enabled: **Saglandi**
- README setup + dataset + sample requests: **Saglandi**

