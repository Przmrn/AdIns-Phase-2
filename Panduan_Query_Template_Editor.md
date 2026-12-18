# Query untuk Template Editor

Katalog PostgreSQL berada di `confins-r3-be-training-onboarding-empty/AdIns.Template.API/querypagingpostgre.json` dan `queryviewpostgre.json`. Katalog SQL Server dan contoh query bawaan tetap dipertahankan.

| Query name | Kegunaan | Filter tetap |
|---|---|---|
| searchAgreement | Landing agreement | Semua status, termasuk NEW tanpa debtor |
| searchPendingAgreement | Credit approval | PAP |
| searchActiveAgreement | Payment receive | LIVE dan BusinessDt <= NextDueDt + GracePeriod |
| searchOverdueAgreement | Collection | LIVE dan BusinessDt > NextDueDt + GracePeriod |
| searchSalesPerson | Lookup sales | Semua sales person |
| searchAssetMaster | Lookup asset | IsActive = true |
| viewAgreement | Detail, header stepper, approval | Agreement ID dari parameter pertama |

## Binding editor

Isi `querystring.name` dengan nama di atas dan environment `LocalHostBE`.
Paging menggunakan `/v1/Generic/GetPagingObjectBySQL`; view menggunakan `/v1/Generic/GetDataViewBySQL`.

Field pencarian dan sort memakai **kolom SQL**, sedangkan property tampilan memakai **alias respons**:

| Search / sort field | Property respons |
|---|---|
| a.agreement_id | AgrmntId |
| a.agreement_no | AgrmntNo |
| a.agreement_dt | AgrmntDt |
| d.full_name | DebtorName |
| a.contract_stat | Status / ContractStat (searchAgreement) |
| a.ntf_amt | JumlahPembiayaan / NtfAmt |
| a.tenor | Tenor |
| a.installment_amt | InstAmt |
| sp.sales_person_name | SalesPersonName |
| sp.sales_nik | SalesPersonNIK |
| r.asset_name | AssetName |
| r.asset_category | AssetCategory |
| r.asset_price | AssetPrice |

Sesuaikan contoh Fachri: `a.agrmnt_no` menjadi `a.agreement_no`, `a.agrmnt_dt` menjadi `a.agreement_dt`, dan `a.inst_amt` menjadi `a.installment_amt`. Pilih hanya field yang tersedia dalam query halaman tersebut. Untuk paging agreement, gunakan sort `a.agreement_id` agar urutan unik; lookup memakai `sp.sales_person_id` / `r.ref_asset_master_id`.

View menerima `{0}` sebagai ID numerik agreement. Hubungkan parameter route `AgrmntId` ke elemen pertama `whereValue` pada editor; contoh view masih berisi array kosong dan perlu diisi. Nama field request API generik mengikuti DTO/package yang digunakan editor.

Lookup sales menyediakan `SalesPersonId`, `SalesPersonName`, `SalesPersonNIK`, dan `SalesPerson` (nama). Lookup asset menyediakan `AssetMasterId`, `RefAssetMasterId`, `AssetName`, `AssetMaster` (nama), `AssetCategory`, dan `AssetPrice`. Alias tambahan mempertahankan binding contoh lookup; gunakan `RefAssetMasterId` bila DTO transaksi memintanya.

`viewAgreement` menyediakan informasi agreement, debtor, sales, dan financial, termasuk alias `Status`, `JumlahPembiayaan`, `InstAmt`, `OSPrincipalAmt`, serta `OSInterestAmt` sesuai contoh. Tab installment dan collection pada contoh menggunakan API transaksi, bukan query view ini.

## Aturan tanggal dan verifikasi

NextDueDt = tanggal paling awal dari `inst_schdl` dengan `inst_paid_amt < inst_amt`; pembayaran parsial tetap belum lunas. Perbandingan menggunakan tanggal tanpa jam. Agreement tanpa angsuran belum lunas tidak masuk payment maupun collection.

Tanggal bisnis diambil dari baris `business_dt` dengan `business_dt_id` terbesar. Ini asumsi pemilihan baris ketika ada lebih dari satu; idealnya tabel berisi satu tanggal bisnis aktif. Jika tabel kosong, kedua paging tersebut kosong; tidak ada fallback ke tanggal komputer.

Ketujuh query telah lolos EXPLAIN pada database lokal. Pengujian ini memvalidasi SQL, tabel, dan kolom; integrasi API generik dan rendering Template Editor masih perlu diuji setelah binding. Restart backend sebelum mencoba katalog baru bila konfigurasi query tersimpan dalam cache.
