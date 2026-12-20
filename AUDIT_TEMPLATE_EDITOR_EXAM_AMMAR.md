# Laporan Audit Template Editor `Exam-phase2-ammar` vs BE & FE Terbaru

> **Sifat laporan:** report-only pada saat audit — tidak ada file Template Editor, BE, maupun FE yang diubah.
> Bagian terakhir dokumen ini berisi **prompt siap pakai untuk AI agent perbaikan**.

| Item | Nilai |
|---|---|
| Tanggal audit | 20 Desember 2026 |
| Menu Template Editor | `Exam-phase2-ammar` (14 halaman) |
| Backend | `confins-r3-be-training-onboarding-empty` — HEAD `9683389` + working tree terbaru (belum semua di-commit) |
| Frontend | `confins-r3-fe-training-empty` (`@adins/uctemplate` v1.12.74-canary.0) |
| Build BE | ✅ **0 Error**, 65 Warning (CS1591 XML-comment dll), ±5 menit |
| Artefak audit | `C:\Users\Adicipta\AppData\Local\Temp\opencode\te-audit\` (`page_template.json`, `details.txt`, file per halaman) |

**Catatan versi:** karena BE yang diaudit adalah *working tree* (banyak file `M`/`??` di `git status`), disarankan perubahan BE di-commit dulu agar versi acuan tidak ambigu.

---

## Ringkasan Eksekutif

BE terbaru sudah jauh lebih selaras dengan Template Editor: **semua endpoint, DTO, dan query yang dibutuhkan TE sudah ada**, dan nama field BE (`AgrmntId`, `AgrmntDt`, `ListAsset`, `DownpaymentAmt`, Gender `M`/`F`) sama dengan yang dikirim/dibaca TE dan FE. Temuan audit sebelumnya yang berupa "endpoint/query/DTO hilang" **sudah tidak berlaku**.

Sisa masalah terkonsentrasi di:

1. **Konfigurasi Template Editor** — 13 butir kecil (path link salah, `whereValue` kosong, tab memanggil endpoint lama, beberapa nama property/variable tidak cocok dengan alias BE, 1 typo variable yang membuat payload submit salah).
2. **Frontend** — 5 butir (`pageName` approval salah, key config `IamR3Web` hilang, 2 file lookup JSON belum dibuat, mekanisme update tabel simulasi).
3. **Satu gap alur** — endpoint approval sudah ada di BE tetapi tidak ada UI yang memanggilnya, sehingga agreement tidak bisa berpindah dari `PAP` ke `LIVE`/`REJ` melalui aplikasi.
4. **Verifikasi runtime** — beberapa hal hanya bisa dipastikan saat aplikasi benar-benar dijalankan (casing JSON, konversi string→int dari form, fetch lookup).

---

## 1. Kondisi BE Terbaru (yang sudah benar, tidak perlu diubah)

### 1.1 Controller & endpoint (`AdIns.Template.API\Controllers\`)

Semua controller memakai route `v{X-Version:apiVersion}/[controller]`, `POST`, `[AllowAnonymous]`, `[ValidateDTO]`, dan me-return `JsonResult` berisi DTO langsung (bukan wrapper `ReturnObject`).

| Controller | Endpoint | Dipakai TE |
|---|---|---|
| `AgrmntController` | `POST /v1/Agrmnt/AddAgrmnt` | `Agreement-add-form-ammar` |
| | `POST /v1/Agrmnt/AddAgrmntAsset` | `Agreement-asset-step2-ammar` |
| | `POST /v1/Agrmnt/SimulasiAngsuran` | tombol simulasi (via FE wrapper) |
| | `POST /v1/Agrmnt/CompleteAgrmnt` | `Agreement-financial-step3-ammar` |
| | `POST /v1/Agrmnt/GetAgrmntHistory` | **seharusnya** kedua tab di `Agreement-view-ammar` (TE masih salah, lihat §2) |
| | `POST /v1/Agrmnt/CreditApproval` | belum ada UI yang memanggil (lihat §4) |
| | `POST /v1/Agrmnt/GetInstSchdlPreview` | belum dipakai TE (opsional untuk preview sebelum approve) |
| | `POST /v1/Agrmnt/GetAgrmntPaymentInfo` | onLoad `Payments-detail-ammar` |
| `DebtorController` | `POST /v1/Debtor/AddDebtorToAgrmnt` | `Agreement-debtor-step1-ammar` |
| `PaymentController` | `POST /v1/Payment/InputPayment` | `Payments-detail-ammar` |
| `CollectionController` | `POST /v1/Collection/CekTagihan` | onLoad `Coll-activity-detail-ammar` |
| | `POST /v1/Collection/SubmitActivity` | submit `Coll-activity-detail-ammar` |
| `GenericController` | `POST /v1/Generic/GetPagingObjectBySQL`, `POST /v1/Generic/GetDataViewBySQL` | semua halaman paging & view |

Semua service terdaftar di DI `Startup.ConfigureBusinessService`: `IAgrmntTrService`, `IDebtorTrService`, `IPaymentTrService`, `ICollectionTrService`, plus transaction-object services (`IAgrmntTrObService`, `ISalesPersonTrObService`, `IMasterSequenceTrObService`, `IRefAssetMasterTrObService`, `IBusinessDateTrObService`, `IGeneralSettingTrObService`).

### 1.2 DTO request/response yang menjadi acuan

| DTO | Field kunci |
|---|---|
| `ReqAddAgrmntObj` → `ResAddAgrmntObj` | Req: `AgrmntDt`*, `GracePeriod`* (Range 1–5), `SalesPersonId`* — Res: `AgrmntId`, `AgrmntNo`, `ContractStat` |
| `ReqAddDebtorToAgrmntObj` → `ResAddDebtorToAgrmntObj` | Req: `AgrmntId`*, `FullName`*, `IdNo`* (max 20), `BirthDt`*, `Gender`* (max 1 char), `Email`* (format email), `PhoneNumber`* (max 15), `Address`* (max 200), `Rt`* int, `Rw`* int, `Kelurahan`*/`Kecamatan`*/`City`* (max 100), `ZipCode`* (max 10), `Occupation`* (max 50), `Income`* — Res: `AgrmntId`, `DebtorId`, `DebtorNo` |
| `ReqAddAgrmntAssetObj` → `ResAddAgrmntAssetObj` | Req: `AgrmntId`*, `ListAsset`* (MinLength 1) berisi `{RefAssetMasterId*, AssetDetailInfo* (max 100)}` — Res: `AgrmntId`, **`OtrAmt`**, `TotalAsset` |
| `ReqSimulasiAngsuranObj` → `ResSimulasiAngsuranObj` | Req: `AgrmntId`*, `DownpaymentAmt`*, `Tenor`* (1–36), `InterestRate`* (0–100) — Res: `OtrAmt`, `DownpaymentAmt`, `NtfAmt`, `Tenor`, `InterestRate`, `OsInterestAmt`, `InstAmt`, `ListInstSchdl[]` item `{InstSeqNo, InstallmentAmount, PrincipalAmount, InterestAmount, OsPrincipalAmount, OsInterestAmount}` |
| `ReqCompleteAgrmntObj` → `ResCompleteAgrmntObj` | Req: `AgrmntId`*, `DownpaymentAmt`*, `Tenor`* (1–36), `InterestRate`* (0–100) — Res: `AgrmntId`, `AgrmntNo`, `ContractStat`, `InstAmt` |
| `ReqGetAgrmntHistoryObj` → `ResGetAgrmntHistoryObj` | Req: `AgrmntId`* — Res: `ListInstSchdl[]` item `{InstSeqNo, InstDueDt, PrincipalAmt, InterestAmt, InstAmt, InstPaidAmt}`, `ListColActivity[]` item `{ActivityDt, ActivityResult, TotalPaidAmt, Notes}` |
| `ReqGetAgrmntPaymentInfoObj` → `ResGetAgrmntPaymentInfoObj` | Req: `AgrmntId`* — Res: `AgrmntNo`, `DebtorName`, `InstAmt`, `NextInstSeqNo` |
| `ReqInputPaymentObj` → `ResInputPaymentObj` | Req: `AgrmntId`*, `ValueDt`*, `PaymentAmt`* — Res: `AgrmntId`, `AgrmntNo`, `InstSeqNo`, `ContractStat` |
| `ReqCekTagihanObj` → `ResCekTagihanObj` | Req: `AgrmntId`* — Res: `AgrmntNo`, `DebtorName`, `OverdueDay`, `TotalInstOverdueAmt`, `OsPrincipalAmt`, `TotalLcAmt`, `ListInstOverdue[]` |
| `ReqSubmitActivityObj` → `ResSubmitActivityObj` | Req: `AgrmntId`*, `ActivityDt`*, `ActivityResult`* (max 15, nilai `Success`/`Failed`), `Notes`* (max 200), `PaidAmt` (opsional) — Res: `AgrmntNo`, `ActivityResult`, `ContractStat` |
| `ReqCreditApprovalObj` → `ResCreditApprovalObj` | Req: `AgreementNo`*, `Status`* (`Acc`/`Reject`) — Res: `AgrmntNo`, `ContractStat`, `TotalInstSchdl` |

### 1.3 Query katalog PostgreSQL (`AdIns.Template.API\`)

`appsettings.json` memakai `DataBaseType: POSTGRESQL`, jadi generic paging/view membaca katalog berikut:

| Query | File | Alias respons |
|---|---|---|
| `searchAgreement` | `querypagingpostgre.json` | `"AgrmntId"`, `"AgrmntNo"`, `"AgrmntDt"`, `"DebtorName"`, `"NtfAmt"`, `"Tenor"`, `"ContractStat"` (LEFT JOIN debtor — agreement `NEW` tanpa debtor tetap tampil) |
| `searchPendingAgreement` | idem | `"AgrmntId"`, `"AgrmntNo"`, `"DebtorName"`, `"NtfAmt"`, `"Tenor"`; filter tetap `contract_stat = 'PAP'` |
| `searchActiveAgreement` | idem | `"AgrmntId"`, `"AgrmntNo"`, `"DebtorName"`, `"AgrmntDt"`, `"InstAmt"`; `LIVE` dan `(SELECT MAX(business_dt) FROM business_dt) <= NextDueDt + grace_period` |
| `searchOverdueAgreement` | idem | sama; dengan `>` |
| `searchSalesPerson` | idem | `"SalesPersonId"`, `"SalesNik"`, `"SalesPersonName"` |
| `searchAssetMaster` | idem | `"RefAssetMasterId"`, `"AssetName"`, `"AssetCategory"`, `"AssetPrice"`; `is_active = true` |
| `viewAgreement` | `queryviewpostgre.json` | `"AgrmntId"`, `"AgrmntNo"`, `"AgrmntDt"`, `"GracePeriod"`, `"SalesPersonName"`, `"OsPrincipalAmt"`, `"OsInterestAmt"`, `"ContractStat"`, `"DebtorName"`, `"OtrAmt"`, `"DownpaymentAmt"`, `"NtfAmt"`, `"Tenor"`, `"InterestRate"`, `"InstAmt"`; `WHERE agrmnt_id = {0}` |
| `viewCreditApproval` | idem | data debtor lengkap untuk approval (belum dipakai TE) |

NextDueDt diambil dari `MIN(inst_due_dt)` pada `inst_schdl` yang belum lunas (`inst_paid_amt < inst_amt`); agreement tanpa angsuran belum lunas tidak masuk payment/collection. Kolom DB memakai nama `agrmnt_id`, `agrmnt_no`, `agrmnt_dt`, `inst_amt`, `downpayment_amt` — sesuai entity (`Agrmnt.cs`, `InstSchdl.cs`, dst.) **dan** sesuai filter/sort yang ditulis TE.

### 1.4 Logika bisnis yang sudah terimplementasi di BE

- Alur status: `NEW → PAP → LIVE → RRD`, `PAP → REJ` (`CommonConstant.cs`).
- Nomor dokumen dari master sequence: `AgrmntNo = "AGR" + yyyyMMdd + SeqNo 5 digit` (`AGRMMNT_NO`/`AGRMNT_NO`), `DebtorNo = "CUST" + SeqNo 5 digit`.
- Rumus flat: `NtfAmt = OtrAmt − DownpaymentAmt`; `OsInterestAmt = NtfAmt × InterestRate/100 × Tenor/12`; `InstAmt = (NtfAmt + OsInterestAmt) / Tenor`; pembulatan 2 desimal `AwayFromZero`.
- Validasi DP per kategori aset via rule engine: rule set `DP_RULE_AMMAR`, data object `Agrmnt` (`ReqDpRuleObj`) → hasil `ResultDp { DpPrcnt, Behaviour }`, behaviour `MIN`/`MAX`. Berlaku di simulasi **dan** complete.
- Approval (`CreditApproval`): hanya dari `PAP`; `Acc` → `LIVE` + generate `inst_schdl` + kirim SLIK ke RabbitMQ (`MAP_SLIK_Ammar`, payload 18 field camelCase) + start workflow Camunda `AgrmntOrigination_Ammar` (business key = `AgrmntNo`); `Reject` → `REJ`.
- Payment (`InputPayment`): hanya `LIVE`; `PaymentAmt` harus sama persis dengan `InstAmt` angsuran berikutnya; menulis `pay_hist_h/d`, mengurangi OS principal/interest; angsuran terakhir → `RRD` dan OS = 0.
- Collection (`CekTagihan`/`SubmitActivity`): hanya `LIVE` dan hanya bila benar-benar overdue melewati grace period; LC = `lateDay × lcRate (general setting) × InstAmt` per angsuran; `Success` wajib `PaidAmt = TotalInstOverdueAmt + TotalLcAmt` persis, lalu melunasi semua angsuran overdue; `Failed` hanya mencatat aktivitas.

### 1.5 Catatan kecil BE (tidak memblokir, boleh dibiarkan)

- `searchActiveAgreement`/`searchOverdueAgreement` memakai `MAX(business_dt)`; Panduan menyebut "baris dengan `business_dt_id` terbesar". Ekuivalen bila tanggal bisnis selalu naik antar-baris. Kolom bertipe `date`, jadi perbandingan date-only sudah aman.
- Dependensi eksternal saat runtime: rule `DP_RULE_AMMAR` harus terkonfigurasi di engine agar simulasi/complete tidak gagal dengan `RULE_NOT_SET`; workflow Camunda dan RabbitMQ SLIK harus tersedia agar `CreditApproval` tidak error di tengah alur.

---

## 2. Perbaikan di Template Editor (13 butir)

Lokasi perubahan adalah halaman menu `Exam-phase2-ammar` di Template Editor. Setelah mengubah halaman, pastikan menekan **Save** di editor (audit ini tidak melakukannya).

| # | Halaman | Komponen / field | Sekarang (salah) | Perbaikan |
|---|---|---|---|---|
| T1 | `Agreement-paging-ammar` | Body link `AgrmntNo` → `path` | `/agreement/agreement-view` (route tidak ada; Angular case-sensitive) | `/Agreement/Agrmnt-view` |
| T2 | `Agreement-paging-ammar` | Body kolom Status → `property` | `Status` (alias query: `ContractStat`) | `ContractStat` — atau ubah alias SQL `searchAgreement` menjadi `AS "Status"` di BE, pilih **satu** sisi yang konsisten |
| T3 | `Agreement-approval-ammar` | Body link `AgrmntNo` → `path` | `/Agreement/agrmnt-view` (route tidak ada) | `/Agreement/Agrmnt-view` (atau `/Agreement/Agrmnt-approval-detail` bila tujuan akhirnya stepper approval) |
| T4 | `Agreement-approval-ammar` | Body kolom jumlah → `property` | `JumlahPembiyaan` (typo, tidak ada di query) | `NtfAmt` |
| T5 | `Agreement-mngmnt-paging-ammar` | Body link `AgrmntNo` | `target: _blank`, `path: ""` → membuka tab kosong | Hapus link (jadikan `text`) atau isi `path: /Agreement/Agrmnt-view`, `target: _self` |
| T6 | `Agreement-view-ammar` | View → `whereValue` | `[]` (kosong) — view tidak pernah menerima ID | Isi `["AgrmntId"]` (elemen pertama = ID numerik untuk `{0}`; nama variable route pada halaman ini memang `AgrmntId`) |
| T7 | Tab `Agreement-schedule-tab-ammar` | Table `getData.apiPath` & `customObjName` | `/v1/Agreement/GetAgreementById`, `InstallmentSchedules` (endpoint tidak ada) | `apiPath: /v1/Agrmnt/GetAgrmntHistory`, `customObjName: ListInstSchdl`. Kolom tabel sudah cocok dengan `ResInstSchdlItemObj` (`InstSeqNo, InstDueDt, PrincipalAmt, InterestAmt, InstAmt`) |
| T8 | Tab `Agreement-collection-tab-ammar` | `apiPath`, `customObjName`, `reqObj.propName`, kolom body | Endpoint lama; `CollectionActivities`; `AgreementId`; kolom `Result` & `PaidAmt` | `apiPath: /v1/Agrmnt/GetAgrmntHistory`, `customObjName: ListColActivity`, `propName: AgrmntId` (value tetap `AgrmntId`), kolom `Result` → `ActivityResult`, `PaidAmt` → `TotalPaidAmt` |
| T9 | `Agreement-detail-ammar` | INFO `OS Principal` & `OS Interest` → `property` | `OSPrincipalAmt`, `OSInterestAmt` (alias query: `OsPrincipalAmt`, `OsInterestAmt`) | `OsPrincipalAmt`, `OsInterestAmt` |
| T10 | `Agreement-asset-step2-ammar` | Lookup field `RefAssetMasterId` → `bindValue` | `RefAssetMasterId ← LookupEv.AssetMasterId` (alias query tidak menyediakan `AssetMasterId`) | `RefAssetMasterId ← LookupEv.RefAssetMasterId` — atau tambah `AS "AssetMasterId"` pada query `searchAssetMaster` di BE |
| T11 | `Payments-detail-ammar` | Form 1 field "Next Installment" → `Variable` | `NextInstallment` (response BE: `NextInstSeqNo`) | `NextInstSeqNo` |
| T12 | `Coll-activity-detail-ammar` | Form 2 DDL "Acitivity Result" → `Variable`, label, dan kondisi `showField` | Variable `AcitivityResult` (typo), sedangkan `reqObj` submit membaca `formRaw.ActivityResult` → BE menerima string literal `"formRaw.ActivityResult"` dan menolak | Rename `Variable` → `ActivityResult`; kondisi showField → `ActivityResult Eq Success`; label `Acitivity Date` → `Activity Date`, `Acitivity Result` → `Activity Result` |
| T13 | `Coll-activity-detail-ammar` | Form 1 field `TotalInstOvd`, `OsPrincipal`, `TotalMcAmt` | Tidak cocok dengan response `ResCekTagihanObj` | Rename `Variable`: `TotalInstOverdueAmt`, `OsPrincipalAmt`, `TotalLcAmt` (label boleh tetap) |

**Sudah benar, jangan diubah:** filter/sort `a.agrmnt_no`, `d.full_name`, `a.contract_stat` (kini cocok dengan kolom DB nyata); DDL Gender `M`/`F` (DTO memang `StringLength(1)`); seluruh field view di `Agreement-view-ammar` selain `whereValue`; link kompatibilitas FE (`/Payment/Payment-Detail`, `/Collection/Collection-Input`, `/Collection/Collection-Detail`, `/Collection/Collection-Paging`, `/Agreement/AgrmntMgmnt-Paging`) — semuanya valid lewat `TemplateNavigationGuard`.

> Mekanisme yang membuat typo T12 berbahaya: `UcTemplate.parseValue` mengembalikan **string literal aslinya** bila key tidak ditemukan di dicts/queryParams. Jadi `formRaw.ActivityResult` yang tidak ada terkirim apa adanya ke BE, bukan `null`.

---

## 3. Perbaikan di Frontend (`confins-r3-fe-training-empty`)

| # | File | Masalah | Perbaikan |
|---|---|---|---|
| F1 | `src\app\components\agreement\agrmnt-approval-paging\agrmnt-approval-paging.component.ts:12` | `pageName = "Agrmnt-approval-ammar"` ≠ id halaman TE `"Agreement-approval-ammar"` → halaman approval tidak termuat | Ubah menjadi `"Agreement-approval-ammar"` |
| F2 | `src\assets\config\enviConfig.json` + `src\app\shared\services\adins-template.service.ts:44` | `baseUrl = envi.IamR3Web`, tetapi key `IamR3Web` tidak ada di `enviConfig.json` → semua fetch lookup runtime menjadi `undefined/assets/form-template/lookup/...` | Tambahkan `"IamR3Web": "<url host FE>"` ke `enviConfig.json` (dan pastikan nilai yang sama ter-seed ke localStorage `envi` saat bootstrap) |
| F3 | `src\assets\form-template\lookup\` | File `Lookup_sales_person_ammar.json` dan `Lookup_asset_ammar.json` **tidak ada** (folder berisi 77 file lookup lain). Runtime `UcTemplate.setLookupObject` selalu mengambil `${baseUrl}/assets/form-template/lookup/${LookupName}.json` bila lookup tidak membawa `pagingInput` inline — definisi di `lookup_store` TE **tidak** dipakai runtime | Buat kedua file (contoh isi di §3.1 dan §3.2) |
| F4 | `src\app\components\agreement\agrmnt-approval-detail\agrmnt-approval-detail.component.ts:98-113` (`updateTable`) | Hanya menulis `table.component.resultData = { Data: rows }` lalu emit `notifyUpdateTable` tanpa `option`. Untuk tabel `isFromApi=false`, `UcTable.fetchData(false)` membaca `dicts["SimulatedInstallmentSchedule"]` (dari `serviceObj.objName = resultData` TE), bukan `component.resultData` → tabel simulasi kemungkinan tetap kosong meskipun response BE benar | Sebelum emit, tulis juga data ke dicts, misalnya `this.ucTemplateService.container.dicts["SimulatedInstallmentSchedule"] = rows;` — atau emit dengan `option: { propName: "SimulatedInstallmentSchedule", isAdd: true, dataAfter: rows }` sesuai kontrak `UcTable`. Verifikasi di browser setelah perbaikan |
| F5 | Template Editor (lookup store) | Definisi `Lookup_asset_ammar` tidak ditemukan di `lookup_store` pada export TE terakhir (hanya ada `Lookup_sales_person_ammar`). Bila definisi TE memang belum dibuat, editor sendiri tidak bisa menampilkan lookup asset | Definisikan lookup di TE sesuai §3.2, **atau** minimal pastikan file FE F3 ada (runtime hanya butuh file FE). Hasil export ulang TE perlu dikonfirmasi |

**Sudah benar, jangan diubah:** seluruh simulasi di `agrmnt-approval-detail.component.ts` selain F4 — request kini cocok dengan DTO (`AgrmntId`, `DownpaymentAmt`, `Tenor`, `InterestRate`), pembacaan `result.ListInstSchdl` cocok, remap `OSPrincipalAmount: item.OsPrincipalAmount` cocok dengan `ResInstSchdlSimulasiItemObj`, `response.ReturnObject ?? response` aman untuk response JSON mentah. Routing `/Agreement/*` dan compat redirect juga sudah benar (`PathConstant.ts`, `agreement-routing.module.ts`, `full-layout.routes.ts`).

### 3.1 Contoh isi `Lookup_sales_person_ammar.json`

Sesuai format file lookup yang sudah ada di repo (mis. `AgencyName.json`) dan definisi `lookup_store` TE (environment `LocalHostBE`, apiVersion `v1`, filter `sp.sales_person_name`, bodyList `SalesNik`/`SalesPersonName`, `propertyId: SalesPersonId`):

```json
{
  "lookupId": "Lookup_sales_person_ammar",
  "title": "Sales Person",
  "component": [
    { "id": "spsalesPersonNameSearchId", "type": "textbox", "label": "Sales Person Name", "name": "sp.sales_person_name", "value": "", "placeholder": "", "datatype": "text" },
    { "id": "spsalesNikSearchId", "type": "textbox", "label": "Sales Person NIK", "name": "sp.sales_nik", "value": "", "placeholder": "", "datatype": "text" }
  ],
  "querystring": { "name": "searchSalesPerson" },
  "orderby": null,
  "headerList": [
    { "type": "sort", "label": "Sales Person Name", "position": "center", "name": "sp.sales_person_name" },
    { "type": "sort", "label": "Sales Person NIK", "position": "center", "name": "sp.sales_nik" },
    { "type": "label", "label": "Select" }
  ],
  "bodyList": [
    { "type": "text", "position": "left", "property": "SalesPersonName" },
    { "type": "text", "position": "left", "property": "SalesNik" },
    { "type": "action", "position": "center", "action": [ { "type": "select", "property": "SalesPersonName" } ] }
  ],
  "propertyId": "SalesPersonId",
  "propertyName": "SalesPersonName",
  "environment": "LocalHostBE",
  "apiVersion": "v1"
}
```

Binding TE yang sudah benar (tidak diubah): `SalesPersonName ← LookupEv.SalesPersonName`, `SalesPersonId ← LookupEv.SalesPersonId`.

### 3.2 Contoh isi `Lookup_asset_ammar.json`

```json
{
  "lookupId": "Lookup_asset_ammar",
  "title": "Asset Master",
  "component": [
    { "id": "rassetNameSearchId", "type": "textbox", "label": "Asset Name", "name": "r.asset_name", "value": "", "placeholder": "", "datatype": "text" }
  ],
  "querystring": { "name": "searchAssetMaster" },
  "orderby": null,
  "headerList": [
    { "type": "sort", "label": "Asset Name", "position": "center", "name": "r.asset_name" },
    { "type": "sort", "label": "Asset Category", "position": "center", "name": "r.asset_category" },
    { "type": "sort", "label": "Asset Price", "position": "center", "name": "r.asset_price" },
    { "type": "label", "label": "Select" }
  ],
  "bodyList": [
    { "type": "text", "position": "left", "property": "AssetName" },
    { "type": "text", "position": "left", "property": "AssetCategory" },
    { "type": "decimal", "position": "right", "property": "AssetPrice", "precision": "0.2" },
    { "type": "action", "position": "center", "action": [ { "type": "select", "property": "AssetName" } ] }
  ],
  "propertyId": "RefAssetMasterId",
  "propertyName": "AssetName",
  "environment": "LocalHostBE",
  "apiVersion": "v1"
}
```

Binding TE setelah perbaikan T10: `RefAssetMasterId ← LookupEv.RefAssetMasterId`, `AssetName ← LookupEv.AssetName`, `AssetCategory ← LookupEv.AssetCategory`, `EstimatedPrice ← LookupEv.AssetPrice`. (`LookupEv` berisi baris terpilih termasuk `propertyId`, jadi `RefAssetMasterId` tersedia meskipun tidak ditampilkan sebagai kolom.)

---

## 4. Gap Alur: Approval Belum Terhubung ke UI

Endpoint `POST /v1/Agrmnt/CreditApproval` `{ AgreementNo, Status: "Acc" | "Reject" }` dan preview `POST /v1/Agrmnt/GetInstSchdlPreview` `{ AgrmntId }` sudah ada di BE, tetapi:

- halaman `Agreement-approval-ammar` hanya menautkan nomor agreement ke halaman view/stepper;
- `Agreement-detail-ammar` memakai `hideSubmit: true` dan tidak punya tombol approval;
- tidak ada komponen FE yang memanggil kedua endpoint itu.

Akibatnya seluruh alur berhenti di status `PAP` — agreement tidak pernah menjadi `LIVE` (sehingga payment & collection tidak bisa diuji) dan tidak pernah `REJ`, kecuali diubah manual di DB.

**Perbaikan yang disarankan (pilih satu pendekatan, kerjakan setelah §2–§3):**

1. **Lewat TE (paling sesuai pola proyek):** tambahkan dua tombol/action pada halaman approval detail dengan `cbCallback` key misalnya `CreditApprovalAcc` dan `CreditApprovalReject`; di wrapper `AgrmntApprovalDetailComponent` tangani kedua key tersebut seperti `SimulasiAngsuran` — kirim `{ AgreementNo: <dari view/query>, Status: "Acc" }` / `"Reject"` ke `/v1/Agrmnt/CreditApproval`, tampilkan pesan sukses/gagal, lalu navigasi ke `/Agreement/Agrmnt-approval-paging`.
2. **Opsional:** tampilkan preview jadwal angsuran sebelum approve dengan memuat respons `GetInstSchdlPreview` (`ListInstSchdl`) ke tabel `isFromApi=false` memakai mekanisme dicts yang sama seperti perbaikan F4.

Catatan: `CreditApproval` juga memicu SLIK (RabbitMQ) dan workflow Camunda; error eksternal tersebut terjadi **setelah** status tersimpan bila `SaveChanges` sudah jalan — jangan mengubah urutan itu tanpa memahami transaksinya.

---

## 5. Matriks Status per Halaman (terhadap BE terbaru)

| # | Halaman TE | Status | Sisa perbaikan |
|---|---|---|---|
| 1 | `Agreement-paging-ammar` | Hampir jalan | T1, T2 |
| 2 | `Agreement-view-ammar` | Belum jalan | T6; tab: T7, T8 |
| 3 | `Agreement-schedule-tab-ammar` | Belum jalan | T7 |
| 4 | `Agreement-collection-tab-ammar` | Belum jalan | T8 |
| 5 | `Agreement-add-form-ammar` | Jalan | Lookup runtime: F2, F3 |
| 6 | `Agreement-debtor-step1-ammar` | Jalan | Verifikasi runtime Rt/Rw (§6) |
| 7 | `Agreement-asset-step2-ammar` | Hampir jalan | T10, F3, F5 |
| 8 | `Agreement-financial-step3-ammar` | Hampir jalan | F4; verifikasi casing `DownPaymentAmt` (§6) |
| 9 | `Agreement-detail-ammar` | Hampir jalan | T9 |
| 10 | `Agreement-approval-ammar` | Hampir jalan | T3, T4, F1 |
| 11 | `Agreement-mngmnt-paging-ammar` | Hampir jalan | T5 |
| 12 | `Payments-detail-ammar` | Hampir jalan | T11 |
| 13 | `Coll-paging-ammar` | Jalan | — |
| 14 | `Coll-activity-detail-ammar` | Belum jalan | T12, T13 |
| 15 | Alur approve (`CreditApproval`) | Belum terhubung | §4 |

---

## 6. Verifikasi Runtime yang Wajib Dilakukan Setelah Perbaikan

Hal berikut tidak bisa dipastikan dari inspeksi statis dan harus dicek di browser/Network tab:

1. **Casing JSON response BE.** Controllers memakai `AddControllers()` (default System.Text.Json camelCase) yang kemudian dikonfigurasi `InitializeFoundation.ConfigureFoundationStartup` dari `AdIns.Core` (mengandung Newtonsoft). `UcTemplate` dan wrapper FE membaca **PascalCase** (`AgrmntId`, `ListInstSchdl`, `OsPrincipalAmt`). Ambil satu response nyata (mis. `AddAgrmnt`) dan pastikan casing-nya PascalCase; bila camelCase, seluruh binding di laporan ini gagal dan konfigurasi serializer BE yang perlu disesuaikan.
2. **Konversi string → int dari form.** `Rt`/`Rw` pada `ReqAddDebtorToAgrmntObj` bertipe `int? [Required]`, sedangkan TE mengirim string dari komponen alamat (`formRaw.Address.AreaCode4`/`AreaCode3`); `GracePeriod` dan `Tenor` juga dikirim string oleh DDL. Periksa payload aktual di Network tab untuk submit debtor (terutama Rt/Rw) dan pastikan tidak 400.
3. **Ejaan `DownPaymentAmt` vs `DownpaymentAmt`.** TE/FE memakai `DownPaymentAmt`, DTO BE `DownpaymentAmt` — binding JSON .NET bersifat case-insensitive sehingga seharusnya cocok; verifikasi pada submit `CompleteAgrmnt` dan `SimulasiAngsuran`.
4. **Lookup runtime.** Setelah F2 + F3: buka lookup sales & asset, pastikan tidak ada request ke `undefined/assets/...`, query `searchSalesPerson`/`searchAssetMaster` terpicu, dan `LookupEv` memuat `SalesPersonId`/`RefAssetMasterId` untuk binding TE.
5. **Tabel simulasi.** Setelah F4: klik Simulasi Angsuran dan pastikan baris muncul dengan kolom `OSPrincipalAmount`/`OSInterestAmount` terisi (bukan kosong/undefined), serta field `NtfAmt`/`InstAmt` ter-update.
6. **Halaman view & tab.** Setelah T6–T8: buka `Agreement-view` dari paging, pastikan header terisi sesuai `AgrmntId`, tab Installment Schedule menampilkan `ListInstSchdl`, dan tab Collection Activity menampilkan `ActivityResult`/`TotalPaidAmt`.
7. **Approval (setelah §4 dikerjakan).** Uji `Acc` (status → `LIVE`, `inst_schdl` terbentuk, agreement muncul di payment receive bila belum overdue) dan `Reject` (status → `REJ`), termasuk perilaku bila workflow Camunda/RabbitMQ tidak tersedia di environment uji.

---

## 7. Urutan Perbaikan yang Disarankan

1. **TE (§2, T1–T13)** — murni konfigurasi, dampak langsung, lalu Save di editor.
2. **FE (§3, F1–F4)** — `pageName`, `IamR3Web`, dua file lookup, `updateTable`.
3. **Runtime check (§6 butir 1–6)** — pastikan tidak ada masalah casing/konversi tersembunyi sebelum lanjut.
4. **Approval UI (§4)** — hubungkan `CreditApproval` (dan opsional preview jadwal).
5. **Uji alur ujung-ke-ujung** sesuai matriks §5: Add → Debtor → Asset → Financial/Simulasi → Complete (`PAP`) → Approval (`LIVE`) → Payment (sampai `RRD`) → Collection untuk yang overdue.

---

## 8. Prompt untuk AI Agent Perbaikan

Salin blok di bawah ini apa adanya ke AI agent (coding agent) yang akan mengerjakan perbaikannya. Prompt ini sengaja dibatasi: perubahan kode hanya di FE (dan BE hanya bila eksplisit diminta), perubahan TE berupa checklist terverifikasi karena TE adalah aplikasi web eksternal.

```text
Kamu adalah coding agent. Kerjakan perbaikan berdasarkan laporan audit di file:
C:\AdIns Academy Batch 2 2026\Projects\Exam-phase2-ammar\AUDIT_TEMPLATE_EDITOR_EXAM_AMMAR.md
Baca laporan itu terlebih dahulu secara utuh (terutama §2, §3, §4, §6), lalu kerjakan tugas berikut.

KONTEKS WORKSPACE:
- Root: C:\AdIns Academy Batch 2 2026\Projects\Exam-phase2-ammar
- BE  : confins-r3-be-training-onboarding-empty  (HEAD 9683389 + working tree terbaru; build terakhir: 0 error, 65 warning)
- FE  : confins-r3-fe-training-empty
- TE  : menu "Exam-phase2-ammar" di aplikasi web Template Editor (BUKAN file kode di workspace)

PRINSIP & GUARDRAIL (WAJIB DIPATUHI):
1. Backup dulu: sebelum mengubah apa pun, jalankan `git stash -u` tidak boleh; sebagai gantinya,
   buat commit backup / branch dari kondisi working tree saat ini (BE maupun FE), dan laporkan hasilnya.
   Jangan ada perubahan yang hilang.
2. BE adalah sumber kebenaran untuk nama: JANGAN mengubah nama DTO, controller, route, nama tabel/kolom DB,
   dan query katalog BE. Jangan lakukan refactor penamaan DB apa pun.
3. Jangan mengubah file di node_modules. Perubahan FE hanya di folder src\.
4. Jangan menekan Save / mengubah apa pun di Template Editor web tanpa instruksi eksplisit user.
   Untuk perubahan TE, cukup hasilkan checklist di §2 laporan (kode T1–T13) yang sudah terverifikasi;
   kerjakan hanya perubahan kode FE/BE di bawah ini.
5. Setiap perubahan harus disertai build: `dotnet build AdIns.Template.sln` untuk BE (target 0 error)
   dan build FE yang relevan. Laporkan output ringkasnya.
6. Jangan menghapus file/fitur yang sudah jalan. Jika menemui perilaku yang bertentangan dengan laporan,
   berhenti dan laporkan sebagai temuan baru, jangan menebak perbaikan diam-diam.

TUGAS — PERBAIKAN FE (kerjakan semua):
F1. Di src\app\components\agreement\agrmnt-approval-paging\agrmnt-approval-paging.component.ts baris 12,
    ubah pageName dari "Agrmnt-approval-ammar" menjadi "Agreement-approval-ammar".
F2. Di src\assets\config\enviConfig.json tambahkan key "IamR3Web" (nilai: URL host web FE yang sama dengan
    pola key *R3Web lain di file itu; bila tidak yakin nilainya, tanyakan user — jangan mengarang URL produksi).
F3. Buat dua file berikut dengan isi persis seperti contoh di §3.1 dan §3.2 laporan (verifikasi format terhadap
    file lookup yang sudah ada, mis. src\assets\form-template\lookup\AgencyName.json):
    - src\assets\form-template\lookup\Lookup_sales_person_ammar.json
      (querystring.name=searchSalesPerson, environment=LocalHostBE, apiVersion=v1,
       filter sp.sales_person_name & sp.sales_nik, bodyList SalesPersonName/SalesNik + action select SalesPersonName,
       propertyId=SalesPersonId, propertyName=SalesPersonName)
    - src\assets\form-template\lookup\Lookup_asset_ammar.json
      (querystring.name=searchAssetMaster, environment=LocalHostBE, apiVersion=v1,
       filter r.asset_name, bodyList AssetName/AssetCategory/AssetPrice + action select AssetName,
       propertyId=RefAssetMasterId, propertyName=AssetName)
F4. Perbaiki updateTable() di src\app\components\agreement\agrmnt-approval-detail\agrmnt-approval-detail.component.ts:
    Pelajari dulu cara UcTable (isFromApi=false) membaca data di node_modules\@adins\uctable dan
    @adins\uctemplate (serviceObj.objName = "SimulatedInstallmentSchedule", dibaca dari dicts),
    lalu perbaiki updateTable(data) agar baris simulasi benar-benar tampil — misalnya menulis data ke
    dicts["SimulatedInstallmentSchedule"] sebelum emit notifyUpdateTable, atau menggunakan `option`
    sesuai kontrak UcTable. Jangan mengubah request/response simulasi yang sudah cocok dengan BE
    (AgrmntId, DownpaymentAmt, ListInstSchdl, OsPrincipalAmount/OsInterestAmount).
    Pastikan resetSimulasi() yang memanggil updateTable([]) juga tetap konsisten setelah perbaikan.

TUGAS — APPROVAL UI (kerjakan hanya bila user menyetujuinya):
A1. Di AgrmntApprovalDetailComponent, tambahkan handler untuk key callback "CreditApprovalAcc" dan
    "CreditApprovalReject" (meniru pola simulasiAngsuran()): POST ke
    {LocalHostBE}/v1/Agrmnt/CreditApproval dengan body { AgreementNo, Status } di mana
    Status = "Acc" untuk approve dan "Reject" untuk reject. AgreementNo diambil dari query param route
    bila ada, selain itu dari data view yang termuat — dokumentasikan sumbernya di kode.
    Setelah sukses, navigasi ke /Agreement/Agrmnt-approval-paging dan tampilkan error dari response bila gagal.
A2. Tuliskan checklist perubahan TE yang dibutuhkan agar A1 bisa dipicu (tombol dengan cbCallback key tersebut
    pada halaman approval detail), dalam format tabel seperti §2 laporan. Jangan menekan Save di TE.

TUGAS — BE (default: TIDAK ada perubahan):
- Jangan ubah BE kecuali build gagal karena perubahan FE, atau user meminta eksplisit salah satu alternatif
  di laporan (mis. alias SQL "Status" untuk T2, atau alias "AssetMasterId" untuk T10). Bila user memilih
  alternatif BE, lakukan perubahan minimal itu saja dan build ulang sampai 0 error.

VERIFIKASI (wajib dijalankan & dilaporkan):
V1. Build BE: `dotnet build AdIns.Template.sln` → target 0 Error. Sebutkan jumlah warning.
V2. Build/check FE dengan perintah standar repo (cek package.json), laporkan hasilnya.
V3. Tuliskan daftar cek runtime manual untuk user sesuai §6 laporan (casing JSON PascalCase,
    payload Rt/Rw string→int pada submit debtor, casing DownPaymentAmt, fetch lookup setelah F2/F3,
    tampilan tabel simulasi setelah F4, tab view setelah T6–T8 bila TE sudah diperbaiki).
    Kamu tidak bisa menjalankan browser aplikasi ini — nyatakan dengan jelas mana yang sudah terverifikasi
    lewat build dan mana yang masih harus dicek user secara manual.
V4. Ringkasan akhir: daftar file yang diubah (path + perubahan 1 kalimat per file), daftar perubahan TE (T1–T13)
    yang masih harus dilakukan user di editor, dan status setiap tugas F1–F4/A1–A2 (selesai / menunggu user).
```

---

*Dokumen ini dibuat dari audit statis terhadap kode BE/FE terbaru dan export Template Editor `Exam-phase2-ammar`. Tidak ada perubahan yang dilakukan pada TE, BE, maupun FE selama audit; satu-satunya efek samping adalah artefak build (`bin`/`obj`) dari `dotnet build` verifikasi.*
