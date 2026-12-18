# Confins R3 · Panduan fullstack untuk tim AdIns Phase 2 Exam

**Kesimpulan utama.** Untuk halaman inquiry atau view, unit yang perlu disepakati tim adalah satu kontrak baca lengkap: environment tujuan, versi API, nama query, parameter, alias kolom, dan bentuk respons. Mengganti label di Angular hanya menyentuh presentasi. Mengganti nama query atau alias dapat menyentuh kedua repository. Contoh nyata yang menghubungkan keduanya adalah **viewAssetType**.

Audit statis atas frontend confins-r3-fe-training-empty dan backend training-empty-be. Path berawalan src/ dihitung dari root frontend. Path berawalan AdIns.Template atau Script/ dihitung dari root solution backend. Pencocokan source tidak membuktikan dua aplikasi pernah berjalan bersama. CLI dotnet tidak tersedia pada lingkungan audit. Build, koneksi database, isi deployment dan respons HTTP aktual belum diuji.

## 1. Satu contoh yang cocok di kedua repository

| Langkah | Bukti yang dapat diperiksa | Konsekuensi |
|---|---|---|
| Pengguna melihat detail Asset Type | FE `src/assets/form-template/AssetCategoryPaging.json`, bagian component[].view.subsection. Konfigurasi memilih FoundationR3Url, v1, /Generic/GetDataViewBySQL dan querystring.name bernilai viewAssetType. Definisi serupa ada di `src/assets/ucviewgeneric/viewAssetType.json`. | URL relatif dan nama query punya fungsi berbeda. Banyak view dapat memakai satu URL controller. |
| API menerima permintaan | BE `AdIns.Template.API/Controllers/Generic/GenericController.cs`, GetDataViewBySQL, baris 77–100. Route versi 1 menerima POST, memakai ValidateDTO dan menerima GenericViewObj. | Controller membaca ConnectionStrings:PostgreSql:DataBaseType. Nilai POSTGRESQL memilih GetDataViewByNpgSQLAsync, cabang lain memilih GetDataViewBySQLAsync. Keduanya melalui IGenericService. |
| Query memilih kolom | BE `AdIns.Template.API/queryview.json`, QueryString.viewAssetType. SELECT memetakan ASSET_TYPE_CODE ke AssetTypeCode dan ASSET_TYPE_NAME ke AssetTypeName. WHERE memakai ASSET_TYPE_ID = {0}. | Komponen membutuhkan identitas baris. Pada template AssetCategoryPaging, whereValue dan fromValue di subsection ini kosong. Sumber nilai {0} pada eksekusi perlu dibuktikan lewat request dari renderer. |
| Hasil kembali ke UI | Controller menempatkan DataTable pada PagingResult.Data dan mengembalikan JsonResult. Dua mainInfo[].property Angular persis AssetTypeCode dan AssetTypeName. | Database dan konfigurasi UI menyepakati nama kolom. Periksa casing hasil serialisasi serta cara renderer membuka envelope sebelum mengikat data. |

**Catatan deployment yang menentukan.** Appsettings bawaan menyebut POSTGRESQL. File PostgreSQL `AdIns.Template.API/queryviewpostgre.json` mendefinisikan viewRoleType, sementara viewAssetType ditemukan di katalog dengan sintaks SQL Server, termasuk WITH(NOLOCK). Jadi kecocokan nama dan alias di atas membuktikan desain kontrak. Ia belum membuktikan view tersebut siap dijalankan pada PostgreSQL bawaan. Pemilihan file di dalam package Foundation/AdIns pada runtime perlu diverifikasi terpisah.

## 2. Anatomi framework .NET

`AdIns.Template.sln` berisi sembilan proyek. Host API menargetkan net6.0. `AdIns.Template.API/AdIns.Template.API.csproj` mencantumkan AdIns.Core 2.10.28, DataAccess 2.3.4, DataModel 2.4.2, Exp 2.2.2, License 2.2.3, Util 2.10.3 dan FPE.Encryption 1.0.5. Foundation.Common, Foundation.Core, Foundation.DTO dan Template.MigrationTables dirujuk sebagai assembly. Saat membaca controller, bedakan implementasi lokal dari pemanggilan kontrak package.

| Proyek | Peran yang terlihat dalam arsip |
|---|---|
| API | Host ASP.NET Core, konfigurasi pipeline, controller generik, katalog query, serta implementasi GenericSvc untuk paging versi 2.1. Lihat Program.cs, Startup.cs dan Controllers/Generic/ di proyek ini. |
| DataAccess | `AdIns.Template.DataAccess/TemplateContext.cs` mewarisi BaseDbContext. OnModelCreating menerapkan ApplyPostgreDataType dan ApplySnakeCaseNamingConvention. Tidak ada DbSet domain yang dideklarasikan pada class ini. |
| Interface dan BusinessService | IIntegrationService dan IRabbitManagerService terpisah dari implementasi. `AdIns.Template.BusinessService/IntegrationService.cs` mewarisi BaseService, menerima context, IHttpContextAccessor, factory IRepository, serta publisher. Dua metode logging membentuk KeyValueObj untuk exchange fanout atau direct. |
| DTO dan Common | Contoh kontrak ada di `AdIns.Template.DTO/Request/Integration/IntegrationRabbitMqHandlerObj.cs`. Konstanta berada di `AdIns.Template.Common/CommonConstant.cs` dan ExceptionConstant.cs. DTO paging controller juga berasal dari namespace package yang diimpor controller. |
| DataModel, QueryPaging dan BatchJob | Ketiganya terdaftar di solution. Source training ini tidak menyediakan rangkaian entity, repository, dan job bisnis lengkap. Walaupun ada proyek QueryPaging, empat katalog JSON yang bisa diedit berada di direktori **API**. |

**Dua jalur akses data.** Startup mendaftarkan TemplateContext sebagai scoped dengan UseNpgsql dan lazy-loading proxies. IntegrationService membentuk repository dari context tersebut. Sebaliknya, GenericController meneruskan DTO dan connection string ke IGenericService atau GenericSvc. Untuk mendiagnosis hasil grid kosong, mulai dari jalur controller dan katalog query yang benar. Menambah DbSet tidak otomatis menambahkan query inquiry. Bukti ada di `AdIns.Template.API/Startup.cs#ConfigureServices`, TemplateContext dan GenericController.

## 3. Urutan hidup aplikasi dan dependensi operasional

1. `AdIns.Template.API/Program.cs` memanggil CreateHostBuilder → UseStartup<Startup> → Build → Run, dengan NLog.
2. `Startup.ConfigureServices` memasang context, Rabbit, controller, CORS, SignalR, InitializeFoundation.ConfigureFoundationStartup, Redis, FPE dan registrasi layanan bisnis. IIntegrationService dipetakan transient ke IntegrationService. Loop konfigurasi Redis tetap mengulang setelah penghitung retry habis jika koneksi gagal. Ini relevan saat Angular belum dapat menjangkau API sama sekali.
3. `Startup.Configure` memasang Swagger, routing, CORS, InitializeFoundation.ConfigureFoundation, authentication, authorization dan cookie policy. Migrasi bersyarat pada EnableMigration. Endpoint mencakup controller dan NotificationHub di /notificationHub. UseExceptionHandler yang menulis respons 500 teks didaftarkan setelah UseEndpoints. Jangan menganggap seluruh error selalu tiba dalam envelope JSON yang sama.
4. Di sisi browser, `src/bootstrap.ts` mengisi cache envi. `src/app/shared/constant/URLConstant.ts` menyusun alamat, dan `src/app/shared/interceptor/httpconfig.interceptor.ts` menambahkan RequestDateTime, AdInsKey, bearer bila tersedia, serta X-Version pada path yang cocok. Interceptor menangani HeaderObj jika ada serta error HTTP. Bukti registrasi authentication di API belum menetapkan skema validasi tiap header pada package Foundation.

## 4. Matriks endpoint dan versi

Seluruh action berikut berada di `AdIns.Template.API/Controllers/Generic/GenericController.cs`. Route class memakai segmen versi di URL. Semua action di bawah memakai HTTP POST dan ValidateDTO.

| Route | Jalur backend | Hal yang perlu dicocokkan dari FE |
|---|---|---|
| /v1/Generic/GetPagingObjectBySQL | GenericPagingObj → IGenericService → jalur PostgreSQL atau SQLConnSP → PagingResult. Action memiliki AllowAnonymous. | `src/app/shared/model/uc-paging-obj.model.ts` memakai LocalHostBE + /v1 serta GetPagingObjectBySQL. Cocokkan base URL dan query yang tersedia pada dialek tujuan. |
| /v1/Generic/GetDataViewBySQL | GenericViewObj → DataTable → PagingResult.Data. | `src/app/shared/UserControl/viewgeneric/viewgeneric.component.ts` pada komponen lokal membaca response["returnObject"]. Bandingkan payload aktual dengan penerima. Kontrak renderer package BREAD juga harus diverifikasi sendiri. |
| /v1/Generic/AddObjectBySQL, UpdateObjectBySQL, DeleteObjectBySQL | Ketiga action meneruskan objek ke IGenericService menggunakan SQLConnSP dan mengembalikan objek respons sukses. | Pemilihan provider baca PostgreSQL tidak otomatis diterapkan pada jalur tulis ini. Bedakan mutasi generik dari endpoint bisnis khusus. |
| /v2.1/Generic/GetPagingObjectBySQL | GenericPagingObjDataTable_V2_1 → new GenericSvc() → SQLConnS → PagingResult. Action memiliki AllowAnonymous. | Cocokkan versi sampai angka minor. AssetCategoryPaging.json sendiri mendeklarasikan v1 pada view dan v2 pada bagian paging. Source controller ini hanya mendeklarasikan versi 1 dan 2.1. |

### Bagaimana filter dan sort sampai ke data

Di FE, `src/app/shared/search/search.component.ts#search` menyusun pageNo, rowPerPage, orderBy dan criteria. `src/app/shared/UserControl/ucgridview/ucgridview.component.ts#searchSort` mengirim pasangan key/value ketika pengguna menekan header. Ini contoh implementasi lokal. Untuk lib-ucpaging, konfigurasi terlihat, tetapi encoding request package perlu dilihat saat runtime.

Di BE versi 2.1, `AdIns.Template.API/Controllers/Generic/GenericSvc.cs#SetQueryString` membaca Select, From, Where, GroupBy dan OrderBy dari QueryPagingConfiguration.PagingSetting berdasarkan QueryString.Name. SetWhereCondAndOrderBy menggabungkan whereQuery, criteria dan sort. GetPagingObjectBySQLAsync meneruskan PageNo, RowPerPage dan bagian query ke SQLService.spGet_ExecuteQueryPagingGenericAsync setelah CheckSQLInjection. Jika IntegrationObj diberikan, alur dapat mengambil DataTable eksternal, menerapkan kriteria khusus DataTable dan menggabungkan hasil lewat DataTableHelper. Perilaku ini terbukti pada **2.1**. Paging v1 mendelegasikan eksekusi ke IGenericService dari package.

## 5. Panduan praktis untuk latihan Sepatu

**Mulai dengan kontrak daftar dan detail yang berbeda.** Contoh paging PostgreSQL yang tersedia, `AdIns.Template.API/querypagingpostgre.json#QueryString.SearchRefUserRole`, memberi alias UserName, RoleCode dan RoleName. Contoh detail di queryviewpostgre.json memakai viewRoleType dengan filter rr.ref_role_id = {0}. SearchRefUserRole tidak mengembalikan RefRoleId dalam SELECT. Bila ingin membuka detail dari satu baris, buat pemetaan ID eksplisit. Pola ini langsung relevan untuk memilih satu Sepatu dari hasil pencarian.

| Gejala | Urutan pemeriksaan tim |
|---|---|
| Daftar tidak tampil | Lihat request Angular → host dan versi → nama query di katalog dialek aktif → criteria dan parameter → Data dan Count aktual. Rujukan FE UcPagingObj dan BE GenericController/GenericSvc. |
| Baris ada, satu kolom kosong | Bandingkan alias hasil SELECT, properti dalam JSON respons, lalu bodyList[].property. headerList[].label hanya judul. Contoh FE `src/assets/form-template/AssetNegative.json`. |
| Detail membuka baris salah atau kosong | Telusuri key baris → parameter navigasi → querystring.whereQuery → urutan placeholder {0} → alias mainInfo[].property. Bandingkan ViewgenericComponent.initiateForm dengan viewRoleType. |
| Label “Kode Sepatu” ingin diganti | Temukan label di metadata halaman. Pertahankan identifier field, nama query dan alias hasil selama kontrak datanya sama. Contoh dua lapisan nama dapat dilihat pada viewAssetType. |
| Login atau Send Daily Master tidak ditemukan di host training | FE memanggil endpoint Foundation melalui URLConstant. Controller login dan action SendMasterDailyToRabbitMq tidak ditemukan di source controller training ini. Adanya RabbitManagerService.Publish di backend membuktikan kemampuan publish, tetapi tidak membuktikan jalur HTTP daily master terhubung ke metode tersebut. |

**Batas kesimpulan untuk tim.** Nama tabel, key query, DTO dan alias khusus Sepatu belum ditetapkan oleh kedua arsip ini. Untuk menyatakan satu fitur siap end-to-end, simpan satu contoh request/response dari deployment tujuan untuk daftar dan satu untuk detail, lalu cocokkan ID serta aliasnya dengan template. Panduan ini dapat dipakai sebagai konteks bersama saat merancang dan meninjau fitur berikutnya.
