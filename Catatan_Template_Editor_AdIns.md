# Catatan Template Editor AdIns

Dipelajari pada 17 Desember 2026 dari 17 JSON di `Template Editor Example/`, snapshot `Template Editor.html`, source frontend/backend dalam repository ini, serta pembacaan UI http://template-editor.ad-ins.com:4000/Editor. Pemeriksaan bersifat statis dan baca UI; belum membuktikan alur transaksi berjalan end-to-end.

## Peran dalam fullstack

Angular menyediakan routing dan wrapper `<adins-uctemplate [pageName]="pageName">`. JSON mendeskripsikan komponen, binding, validasi, navigasi, dan aksi API. Package `@adins/uctemplate` merender konfigurasi. Backend menjalankan query serta aturan bisnis dan penyimpanan.

Dua jalur masuk terlihat di source: route `BREAD/:page` langsung memakai UcTemplateComponent, dan komponen fitur di `src/app/components/` memasang wrapper dengan pageName. AdinsTemplateService memasok environment, envConfig, listEnvironments, URLConstant, dan NavigationConstant; LocalHostBE dipetakan ke envi.LocalHostBE. AdInsExecutorService mendaftarkan fungsi tambahan melalui setExecutor. Mekanisme pemilihan sumber template dan cache di dalam package belum diverifikasi.

## Peta contoh

| Kelompok | File contoh | Kontrak utama |
|---|---|---|
| Paging agreement | Agrmnt-paging-fachri | query searchAgreement; link membawa AgrmntId |
| Tambah agreement | Add-agreement-fachri | AgrmntDt, GracePeriod, lookup SalesPerson; /v1/Agreement/AddAgreement |
| Wizard | Credit-approval-detail-fachri | stepper Debtor → Asset → Financial Detail |
| Debtor | Debtor-detail-data-fachri | form termasuk ADDRESS; /v1/Debtor/AddDebtor; NextStep setelah sukses |
| Asset | Asset-debtor-fachri | formarray AgrmntAssetList; /v1/AgrmntAsset/AddAgrmntAsset; map OtrAmt dan NextStep |
| Financial | Detail-agreement-fachri | callback DP dan simulasi; tabel SimulatedInstallmentSchedule; /v1/Agreement/CompleteAgrmnt |
| Detail | Agrmnt-view-fachri | query viewAgreement; tab installment dan collection |
| Tab | Installment-schedule-tabs-fachri, Collection-activity-tabs-fachri | GetAgreementById; customObjName InstalmentSchedules / CollectionActivities |
| Approval | Agreement-approval-paging-fachri, Agreement-approval-view-fachri | searchPendingAgreement; simulasi; CreditApproval dengan Aksi Approve/Reject |
| Payment | Agreement-management-paging-fachri, Payment-input-detail-fachri | searchActiveAgreement; GetAgreementById; /v1/Payment/InputPayment |
| Collection | Col-paging-fachri, Col-activity-detail-fachri | searchOverdueAgreement; CekTagihan; SubmitActivity |
| Lookup | lookup/Lookup_asset_fachri, lookup/Lookup_sales_person_fachri | searchAssetMaster / searchSalesPerson; hasil dipakai melalui LookupEv |

Nama file dalam tabel tanpa ekstensi .json.

## Cara membaca JSON

- Root halaman: id, title, component[], listBtn, onInit, onSubmit, serviceUrl, metadata. Lookup memiliki skema tersendiri: lookupId, querystring, headerList, bodyList, propertyId, propertyName.
- Komponen halaman: paging, view, form, formarray, table, tabs, stepper.
- Paging: querystring.name menunjuk nama query; field pencarian name seperti a.agrmnt_no menunjuk kolom query; bodyList.property seperti AgrmntNo menunjuk properti respons. Label hanya teks tampilan.
- Form: Type, Variable, IsRequired, IsReadonly, IsHide dan Action mengatur input. Payload disusun melalui reqObj dengan propName dan propValue, misalnya AgrmntDt dari formRaw.AgrmntDt.
- Lookup: LookupName memakai bentuk ${Lookup_asset_fachri}; bindValue memindahkan LookupEv.AssetMasterId dan properti lain ke field form.
- Aksi: http, link, toaster, function; onSuccess/onError mengatur tindak lanjut. mapResToDict memetakan hasil ke dictionary. isOverrideSubmit mengaktifkan alur submit yang dikonfigurasi.
- Tabel: isFromApi + getData untuk mengambil data, atau resultData untuk sumber data yang sudah tersedia. customObjName harus cocok dengan bentuk respons, termasuk ejaan dan casing.
- Komposisi: panel.content merujuk ID template anak. Contoh stepper memakai function NextStep setelah penyimpanan. Parameter/dictionary yang diwariskan tetap perlu dibuktikan di runtime, terutama ketika params atau whereValue kosong.
- cbCallback seperti DownPaymentAmt, SimulasiAngsuran, PaymentAmt dan PaidAmt menandai kebutuhan callback; deklarasinya saja belum membuktikan perhitungan berjalan.

## Penyesuaian sebelum dipakai di proyek ini

1. Nama template belum sama. Wrapper paging lokal memakai Agrmnt-paging, sedangkan contoh memakai Agrmnt-paging-fachri. Wrapper view memakai Agrmnt_view, sedangkan contoh Agrmnt-view-fachri. Samakan pageName, ID template yang dimuat, dan panel.content secara konsisten.
2. Route contoh seperti /components/Agreement/Agrmnt-view berbeda dari konstanta lokal agreement/agreement-view. Periksa seluruh tujuan navigasi terhadap route aplikasi aktual.
3. API contoh berbeda dari backend lokal. AgrmntController menyediakan AddAgrmnt, AddAgrmntAsset, SimulasiAngsuran, CompleteAgrmnt di bawah /v1/Agrmnt; contoh menggunakan /v1/Agreement dan /v1/AgrmntAsset. Debtor lokal menyediakan AddDebtorToAgrmnt, sedangkan contoh memanggil AddDebtor. Sesuaikan DTO dan respons juga, bukan hanya URL.
4. Nama query searchAgreement, searchPendingAgreement, searchActiveAgreement, searchOverdueAgreement, searchSalesPerson, dan viewAgreement tidak ditemukan dalam pencarian katalog JSON API lokal saat pemeriksaan. Siapkan/pastikan katalog pada backend tujuan.
5. Wrapper fitur lokal yang dibaca baru memasang pageName dan tidak memiliki binding callback. Pencarian source app tidak menemukan implementasi SimulasiAngsuran atau callback DP/payment tersebut. Perlu integrasi tambahan sesuai API package yang tersedia.
6. InstalmentSchedules pada tab dan InstallmentSchedules pada payload approval berbeda ejaan. Jangan menggantinya berdasarkan asumsi; cocokkan dengan DTO/JSON respons backend tujuan.

## Editor dan snapshot

UI editor online berhasil dibuka dan menunjukkan v1.13.3m - TRAINING dengan menu ShoeStock-Ammar. Snapshot HTML lokal menunjukkan Exam-Academy-Fachri dengan halaman yang sesuai JSON contoh. Keduanya bukan menu yang sama pada saat pemeriksaan.

Menu File yang terlihat menyediakan Create New Menu, Load Menu, Save Menu, Save As a Template, Synchronize, Download By..., Manage Lookup, Manage DDL Environment, dan Manage Custom Component. Efek penyimpanan/sinkronisasi belum diuji. Tidak ada aksi Save, Synchronize, import, atau transaksi yang dijalankan.

HTML merupakan snapshot tersimpan dan merujuk folder Frontend Editor_files yang tidak tersedia di root repository; ia berguna sebagai referensi tampilan, bukan salinan aplikasi editor yang lengkap.

Untuk tahap implementasi, mulai dari kontrak satu paging dan satu detail: route → pageName → JSON → environment/API/query → parameter/DTO → alias respons. Lalu sambungkan form, lookup, callback, stepper, approval, payment dan collection bertahap berdasarkan FSD proyek.
