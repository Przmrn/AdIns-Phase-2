# Arsitektur frontend Confins R3 · AdIns Phase 2 Exam

Audit statis atas working tree dalam `confins-r3-fe-training-empty.zip`. Semua path dihitung dari direktori `confins-r3-fe-training-empty/`. Manifest aplikasi bernama `apex`, versi `3.2.0-4`. Proyek CLI bernama `matngular`. Lihat `package.json` dan `angular.json`.

**Keputusan pertama saat membuat fitur** adalah memilih antara halaman deklaratif dan komponen Angular lokal. Untuk halaman seperti pemetaan role, kontrak terletak pada JSON, alias executor, parameter, dan fungsi POST. Untuk alur seperti pengiriman daily master, kontrak terletak pada child route, FormGroup, dan metode submit komponen. Keduanya dijelaskan sampai ke batas API di bawah. Bukti awal ada di `src/app/shared/routes/full-layout.routes.ts`, `src/assets/form-template/Roleformdetail.json` dan `src/app/integration/integration-routing.module.ts`.

## Fase 1 · Inventaris package dan API yang dapat dibuktikan

`package.json#dependencies` berisi 43 dependency langsung berscope `@adins` serta `ucpaging` tanpa scope. Lockfile mencatat tarball npm untuk yang terakhir dan dependensinya pada beberapa UC AdIns. Kepemilikan penerbit dan status privatnya tidak dapat ditetapkan dari nama. Flag `private` pada manifest berlaku untuk aplikasi. Arsip tidak menyertakan `node_modules/`, tarball package atau metadata Angular package. Satu deklarasi ambient di `src/typings.d.ts` antara lain mendeklarasikan `module-fou/Module`. Ia tidak mendeskripsikan API UC. Audit tidak memasang dependency, menjalankan aplikasi, atau mengakses backend.

**Cara membaca tabel.** Versi kiri berasal dari manifest, versi kanan dari `package-lock.json#packages[node_modules/<nama>].version`. Angka setelah simbol menghitung berkas TypeScript berbeda di `src/` dengan named import aktif. Ini mengukur penggunaan langsung, bukan pemanggilan runtime atau pemakaian transitif oleh template. Kode I menunjuk path persis pada indeks di bawah. Untuk baris tanpa import, kolom area hanya menjelaskan domain yang ditunjukkan nama package. Implementasi, decorator, selector dan public API lengkapnya belum dapat diverifikasi. Untuk baris yang mengimpor modul saja, batas buktinya adalah ketersediaan modul di pemakai.

| Package | Manifest → lock | Area | Simbol impor langsung × jumlah berkas | Bukti pemakai |
|---|---|---|---|---|
| `@adins/fe-core` | ^1.4.2 → 1.4.2 | Konteks aplikasi, navigasi safe URL, logging | `NgxRouterService` ×8, `LoggingService` ×3, `AppContextService` ×2, `LoggingInterceptor` ×1 | I1, I2, I3, I4, I6, I7, I9, I10, I12, I14, I15, I19 |
| `@adins/form-engine` | 1.0.2 → 1.0.2 | Mesin form | — | Manifest dan lock |
| `@adins/integration` | ^1.2.0 → 1.2.0 | Konfigurasi penyedia identitas melalui AuthService | `AuthService` ×1 | I13 |
| `@adins/uc-attribute` | 3.1.3-canary.0 → 3.1.3-canary.0 | Atribut dinamis | — | Manifest dan lock |
| `@adins/uc-directive-clear-currency` | 1.0.2 → 1.0.2 | Directive pembersihan nilai mata uang | — | Manifest dan lock |
| `@adins/uc-directive-upper-case` | 3.0.1 → 3.0.1 | Directive huruf kapital | `UcDirectiveUpperCaseModule` ×1 | I3 |
| `@adins/uc-directive-validate-date` | 3.0.5 → 3.0.5 | Directive validasi tanggal | `UcDirectiveValidateDateModule` ×1 | I3 |
| `@adins/uc-file-upload` | 1.0.4 → 1.0.4 | Unggah berkas | — | Manifest dan lock |
| `@adins/uc-show-errors` | 3.0.5-canary.0 → 3.0.5-canary.0 | Pesan validasi kontrol | `UcShowErrorsModule` ×3 | I3, I8, I22 |
| `@adins/uc-subsection` | 3.1.1-canary.0 → 3.1.1-canary.0 | Judul dan panel subseksi | `UcSubsectionModule` ×4 | I3, I5, I21, I22 |
| `@adins/ucaddress` | 3.1.17-canary.0 → 3.1.17-canary.0 | Input alamat | `UcaddressModule` ×1 | I3 |
| `@adins/ucaddtotemp` | 3.1.3-canary.0 → 3.1.3-canary.0 | Pemilihan baris ke daftar sementara | `UcaddtotempModule` ×2 | I3, I22 |
| `@adins/ucapproval` | 1.0.12 → 1.0.12 | Approval | — | Manifest dan lock |
| `@adins/ucapproval-history` | 3.0.6-canary.0 → 3.0.6-canary.0 | Riwayat approval | — | Manifest dan lock |
| `@adins/ucapproval-r3` | 3.2.5-canary.0 → 3.2.5-canary.0 | Approval R3 | — | Manifest dan lock |
| `@adins/ucapprovalcreate` | 3.2.6-canary.0 → 3.2.6-canary.0 | Pembuatan approval | — | Manifest dan lock |
| `@adins/ucapprovalgeneralinfo` | 3.0.4-canary.0 → 3.0.4-canary.0 | Informasi umum approval | — | Manifest dan lock |
| `@adins/ucapprovalhist` | 1.0.16 → 1.0.16 | Riwayat approval | — | Manifest dan lock |
| `@adins/ucapprovalrecommendation` | 1.0.1 → 1.0.1 | Rekomendasi approval | — | Manifest dan lock |
| `@adins/ucapprovalsummary` | 1.0.3 → 1.0.3 | Ringkasan approval | — | Manifest dan lock |
| `@adins/ucapproveby` | 1.0.2 → 1.0.2 | Pemilih approver | — | Manifest dan lock |
| `@adins/ucattribute2` | 1.1.1 → 1.1.1 | Atribut versi 2 | — | Manifest dan lock |
| `@adins/ucdashboard2` | 1.0.16 → 1.0.16 | Dashboard | — | Manifest dan lock |
| `@adins/ucdatepicker` | 1.0.2 → 1.0.2 | Pemilih tanggal | — | Manifest dan lock |
| `@adins/ucdropdownlist` | 3.0.1-canary.0 → 3.0.1-canary.0 | Daftar pilihan | `UcdropdownlistModule` ×1 | I3 |
| `@adins/ucdropdownsearch2` | 3.1.2 → 3.1.2 | Pencarian pilihan dropdown | `Ucdropdownsearch2Module` ×2 | I2, I3 |
| `@adins/ucform` | 3.7.43-canary.0 → 3.7.43-canary.0 | Form | `UcformModule` ×1 | I2 |
| `@adins/ucformarray` | 3.2.29-canary.0 → 3.2.29-canary.0 | Form berulang | `UcformarrayModule` ×1 | I2 |
| `@adins/ucgridfooter` | 3.1.3-canary.0 → 3.1.3-canary.0 | Footer grid | `UcgridfooterModule` ×3, `UcgridfooterComponent` ×1 | I3, I11, I21, I22 |
| `@adins/ucgridview` | 3.7.21-canary.0 → 3.7.21-canary.0 | Grid untuk menampilkan data | `UcgridviewModule` ×1 | I3 |
| `@adins/ucloginhist` | ^1.0.0 → 1.0.0 | Riwayat login | `UcloginhistModule` ×1, `UcloginhistComponent` ×1 | I2, I15 |
| `@adins/uclookupgeneric` | 3.1.4-canary.0 → 3.1.4-canary.0 | Lookup generik | `UclookupgenericModule` ×2 | I3, I22 |
| `@adins/ucmoduleselection` | 3.0.3 → 3.0.3 | Pemilihan modul | `UcmoduleselectionModule` ×1 | I8 |
| `@adins/ucnotification` | 3.0.0 → 3.0.0 | Notifikasi | `UcnotificationModule` ×1, `UcnotificationComponent` ×1 | I15, I20 |
| `@adins/ucpaging` | 3.2.5-canary.0 → 3.2.5-canary.0 | Paging | `UcpagingModule` ×2 | I3, I22 |
| `@adins/ucreport` | 3.2.1-canary.0 → 3.2.1-canary.0 | Laporan | — | Manifest dan lock |
| `@adins/ucsearch` | 3.5.12-canary.0 → 3.5.12-canary.0 | Pencarian | `UCSearchModule` ×3, `UCSearchComponent` ×1 | I3, I11, I21, I22 |
| `@adins/uctable` | 1.1.22-canary.0 → 1.1.22-canary.0 | Tabel | — | Manifest dan lock |
| `@adins/uctemplate` | ^1.12.74-canary.0 → 1.12.74-canary.0 | Halaman BREAD, konfigurasi template dan registrasi executor | `ExecutorService` ×2, `UcTemplateService` ×2, `UcTemplateComponent` ×1 | I2, I16, I17, I18 |
| `@adins/ucthingstodo` | 3.0.3-canary.0 → 3.0.3-canary.0 | Daftar pekerjaan | `UcthingstodoModule` ×1 | I22 |
| `@adins/ucupload` | 3.0.9-canary.0 → 3.0.9-canary.0 | Unggah | `UcuploadModule` ×1 | I3 |
| `@adins/ucviewfileupload` | 1.1.4 → 1.1.4 | Tampilan berkas unggahan | — | Manifest dan lock |
| `@adins/ucviewgeneric` | 3.4.14-canary.0 → 3.4.14-canary.0 | View generik | `UcviewgenericModule` ×1 | I3 |
| `ucpaging` | 2.0.10 → 2.0.10 | Paging | — | Manifest dan lock |

**Indeks lokasi import**

| Ref | Berkas |
|---|---|
| I1 | `src/app/app.component.ts` |
| I2 | `src/app/app.module.ts` |
| I3 | `src/app/components/adins-module/adins.module.ts` |
| I4 | `src/app/integration/daily-master-continuous-form/daily-master-continuous-form.component.ts` |
| I5 | `src/app/integration/integration.module.ts` |
| I6 | `src/app/layouts/content/content-layout.component.ts` |
| I7 | `src/app/pages/content-pages/change-password/change-password.component.ts` |
| I8 | `src/app/pages/content-pages/content-pages.module.ts` |
| I9 | `src/app/pages/content-pages/login/login-page.component.ts` |
| I10 | `src/app/shared/AdInsHelper.ts` |
| I11 | `src/app/shared/UserControl/lookupgeneric/lookupgeneric.component.ts` |
| I12 | `src/app/shared/UserControl/viewgeneric/viewgeneric.component.ts` |
| I13 | `src/app/shared/auth/confins-auth.service.ts` |
| I14 | `src/app/shared/interceptor/logs.interceptor.ts` |
| I15 | `src/app/shared/navbar/navbar.component.ts` |
| I16 | `src/app/shared/routes/full-layout.routes.ts` |
| I17 | `src/app/shared/services/adins-executor.service.ts` |
| I18 | `src/app/shared/services/adins-template.service.ts` |
| I19 | `src/app/shared/services/application-context.service.ts` |
| I20 | `src/app/shared/shared.module.ts` |
| I21 | `src/app/shared/sharing.module.ts` |
| I22 | `src/app/shared/sharingcomponent.module.ts` |

**Makna relasi dalam lockfile.** Entri `node_modules/@adins/ucpaging.peerDependencies` menyebut `ucgridfooter`, `ucgridview`, dan `ucsearch` dalam scope AdIns. Entri `@adins/ucform` menyebut antara lain directive mata uang, uppercase, tanggal, error, address dan lookup. Entri `@adins/uctemplate` menyebut form, formarray, paging, viewgeneric, report, approval, dan juga nama persis `@adins/ucattribute`, berbeda dari dependency langsung `@adins/uc-attribute`. Deklarasi peer saja tidak membuktikan instalasi berhasil. Lockfile untuk `ucpaging` tanpa scope memiliki salinan nested `@adins/ucgridfooter@1.0.3`, `@adins/ucgridview@2.3.7`, dan `@adins/ucsearch@2.15.1`. Import aplikasi untuk paging menunjuk `@adins/ucpaging`.

**Directive dan pipe.** Impor package yang terbukti untuk uppercase dan validasi tanggal adalah NgModule pada tabel. Tidak ada named import pipe dari package AdIns di pemindaian ini. `SafePipe` dan `ToggleFullscreenDirective` adalah deklarasi lokal yang diekspor `src/app/shared/shared.module.ts`. `MatchHeightModule` diimpor dashboard dari `src/app/shared/directives/match-height.directive.ts`. Bedakan class lokal ini dari public API package.

## Fase 2 · Struktur modular dan batas tanggung jawab

| Lokasi atau modul | Tanggung jawab dan arah dependensi |
|---|---|
| `src/app/app.module.ts` | Shell browser. Mendeklarasikan root, dua layout, dialog dan halaman 404. Menyediakan guard, context, executor, logging, toast dan interceptor. |
| `src/app/layouts/full/full-layout.component.html` dan `src/app/layouts/content/content-layout.component.html` | Host navigasi dengan outlet. Layout penuh menyusun sidebar, navbar, konten, footer. Rute akun memakai layout content. |
| `src/app/integration/integration.module.ts`, `src/app/dashboard/dashboard.module.ts` | Feature memiliki deklarasi halaman dan mengimpor routing sendiri. Integration memperoleh form dan UC lewat AdInsModule. Dashboard memakai SharedModule dan SharingComponentModule. |
| `src/app/components/adins-module/adins.module.ts` | Agregator untuk template fitur. Mengekspor forms, router, subsection, paging, lookup, dropdown, upload, view, serta modul directive. Juga memiliki provider HTTP. |
| `src/app/components/adins-module/adins-shared.module.ts` | Modul kecil khusus translasi. Mengimpor TranslateModule.forChild() dan mengekspor TranslateModule. Loader root di AppModule memakai URLConstant.GetMultiLangDictionary. |
| `src/app/shared/shared.module.ts` | Shell UI bersama. Navbar, sidebar, footer, customizer, notifikasi, SafePipe dan directive fullscreen. |
| `src/app/shared/sharing.module.ts` dan `src/app/shared/sharingcomponent.module.ts` | Yang pertama mengumpulkan modul UI termasuk Material dan UC. Yang kedua mendeklarasikan adapter lokal seperti LookupgenericComponent, SearchComponent dan ViewgenericComponent. Nama class dan selector penting ketika ada kontrol lokal serta package dengan tugas serupa. |
| `src/app/shared/constant/URLConstant.ts`, `src/app/shared/PathConstant.ts`, `src/app/shared/NavigationConstant.ts` | Endpoint API, segmen path, dan tujuan navigasi berada di tiga tempat. URL relatif API juga dipetakan di `src/assets/urlConstant.json`. |
| `src/app/shared/model/`, `src/app/shared/function/`, `src/app/shared/services/` | DTO dan model input UC, fungsi bisnis yang bisa didaftarkan ke executor, dan adapter layanan. Contoh konkret adalah RequestDateObj, saveListAuthForm dan AdInsExecutorService. |
| `src/assets/form-template/`, `src/assets/form-setting/`, `src/assets/ucpaging/`, `src/assets/ucviewgeneric/`, `src/assets/uclookup/` | Definisi UI berbentuk data. Ada 1.218 file JSON di bawah form-template dalam arsip ini. Misalnya Roleformdetail.json mendefinisikan satu halaman, sedangkan dummySet.json di form-setting hanya berisi konfigurasi field. Keberadaan aset belum membuktikan ia dapat dicapai lewat menu. |

**Versi toolchain.** README.md menyebut CLI 7.0.2 sebagai generator awal. Untuk snapshot ini, `package.json` mendeklarasikan @angular/core 13.4.0, router 13.2.3, forms 13.2.2, CLI 13.1.3, TypeScript 4.5.4 dan RxJS 7.5.2. Direktori `test/api/` berisi contoh PHP termasuk auth.php dan isLoggedIn.php. Alur login yang dijelaskan di bawah merujuk URLConstant pada komponen aktif.

**Batas modul dan instance.** Root memakai `RouterModule.forRoot`, routing fitur memakai `forChild`, dan route induk memanggil `loadChildren: () => import(...)`. Dependensi yang dapat ditiru adalah routing induk → modul fitur → routing fitur dan modul UC. Tempatkan DTO yang dibutuhkan kedua sisi di shared. Hindari impor dari shared kembali ke modul fitur. Di tingkat berkas sudah ada siklus impor antara `src/app/shared/logger/log-publishers.ts` dan `src/app/shared/logger/log.service.ts`. Siklus referensi TypeScript ini belum membuktikan siklus injeksi saat runtime.

**Provider perlu diaudit per jalur.** AppModule mendaftarkan LogsInterceptor lalu HttpConfigInterceptor. AdInsModule mengimpor HttpClientModule, menyediakan LoggingService dan mendaftarkan kedua interceptor dalam urutan terbalik. DashboardModule juga mendaftarkan HttpConfigInterceptor. Karena itu, jangan menganggap semua fitur berbagi penghitung spinner atau mengeksekusi satu urutan global. Jumlah instans aktual memerlukan pengamatan runtime. Untuk adapter, injeksikan token yang diminta konsumen. `useClass` pada AppModule dan `providedIn: 'root'` pada class konkret bukan bukti kedua token memiliki instance yang sama. Lihat `src/app/app.module.ts`, `src/app/dashboard/dashboard.module.ts`, `src/app/components/adins-module/adins.module.ts` dan `src/app/shared/services/adins-executor.service.ts`.

## Fase 3 · Lifecycle dari browser sampai API

### 3.1 Build, konfigurasi, dan bootstrap

1. `angular.json` menetapkan builder browser `ngx-build-plus:browser`, index `src/index.html`, main `src/main.ts`, config TS `src/tsconfig.app.json`, serta menyalin `src/assets`. Index memuat `<app-root>`. `tsconfig.json` memakai resolusi node, ES2020, Ivy, decorator dan impor JSON. Konfigurasi app meng-extend root dan menunjuk main serta polyfills.
2. `webpack.config.js` mengaktifkan ModuleFederationPlugin, shared singleton Angular core/common/http/router dan ngx-spinner. Blok remotes dan exposes berupa komentar. `webpack.prod.config.js` memakai kembali konfigurasi ini. Rute pada `src/app/shared/routes/full-layout.routes.ts` memuat modul lokal. Singleton federation dan provider Angular berada di tingkat yang berbeda.
3. `src/main.ts` mengimpor `./bootstrap` secara dinamis. `src/bootstrap.ts` memanggil enableProdMode bila environment.production, melakukan fetch relatif ke `assets/config/enviConfig.json`, menyimpan hasil JSON sebagai `localStorage['envi']`, lalu menjadwalkan bootstrapModule(AppModule) dengan jeda 1.000 ms. Inisialisasi ini terjadi sebelum bootstrap Angular. Tidak ditemukan registrasi APP_INITIALIZER di source TS. Kegagalan fetch hanya dicatat, dan promise response.json() tidak dikembalikan ke catch luar.
4. `src/app/shared/constant/URLConstant.ts` membaca `envi` melalui getter dengan fallback impor statis `src/assets/config/enviConfig.json`. Banyak endpoint, termasuk SendMasterDailyToRabbitMq, berupa **field static yang dihitung saat class dievaluasi**. Modul AppModule sudah diimpor dalam bootstrap.ts. Selesainya fetch sebelum bootstrap komponen belum menjamin setiap field statis dihitung ulang dengan cache baru.
5. `src/app/app.module.ts` melakukan bootstrap AppComponent, memasang loader translasi, ToastrModule.forRoot, CookieModule.forRoot dan registrasi service worker bersyarat environment.production. `src/app/app.component.ts` menghubungkan NgxRouterService ke AdInsHelper, menyimpan enableSafeUrl dan Version, dan memantau identitas. HTML root menyediakan spinner bernama, spinner default dan router-outlet.

| Aspek konfigurasi | Nilai dan konsekuensi yang terlihat di source |
|---|---|
| Environment browser | `src/environments/environment.ts` memakai Module IAM, production false, identityProviders.enabled false, isCore true, SpinnerOnHttpPost false dan useSafeUrl true. Pada `src/environments/environment.dev.ts` serta `src/environments/environment.prod.ts`, production dan identityProviders.enabled bernilai true. |
| Target produksi | `package.json#scripts.build` menetapkan base href /FOUNDATION_CORE_DEV/ dan konfigurasi production. Blok **browser build.production** di `angular.json` mengatur optimisasi/AOT tanpa fileReplacements. Beberapa replacement ada di target server, termasuk tujuan yang filenya tidak ada di arsip. Jangan menyimpulkan build browser memakai environment.prod.ts hanya dari nama perintahnya. |
| Proxy pengembangan | File aktual `proxyconfig.json` mendefinisikan /api menuju localhost:1234 dengan changeOrigin. `angular.json#serve.options` tidak menunjuk proxyConfig dan `package.json#scripts.start` hanya menjalankan ng serve. Aktivasi proxy belum terbukti pada perintah default. |
| Konfigurasi runtime vs alias engine | `src/app/shared/services/adins-template.service.ts` mengisi envConfig, urlConstant, navConstant, moment, listEnvironments dan baseUrl dari envi.IamR3Web. JSON bawaan `src/assets/config/enviConfig.json` tidak memuat key persis IamR3Web. Verifikasi key pada config deployment ketika fitur membutuhkan baseUrl ini. |

### 3.2 Login, identitas, menu dan tombol

| Tahap | Alur berdasarkan handler aktif |
|---|---|
| Memasuki login | `src/app/pages/content-pages/login/login-page.component.ts` memakai template login-page-new.component.html. Constructor membaca query melalui NgxRouterService, mengambil daftar provider, dan memeriksa cookie UserAccess. Jalur token menjalankan LoginWithToken di ngOnInit, menyimpan sesi dan mengambil daftar form aktif. Jalur callback code memakai LoginByCode, menyimpan token pada ConfinsAuthService, membaca preferred_username lewat introspect lalu memanggil getUserDetail. |
| Login username | LoginPageComponent.onSubmit memilih LoginV4 jika identityProviders.enabled, selainnya LoginV2. Respons locked mengubah mode layar. Jalur normal menyimpan token pada service dan memanggil GetListJobTitleByUsernameAndModuleV2 serta GetUserEmpByUsername. IsNeedUpdatePassword menuju ganti password. OTP mengikuti GetOtpProperties, SendOtp dan ConfirmOtp bila dikonfigurasi. selectRole membuka RolePickService. |
| Opsi provider | `src/app/shared/auth/confins-auth.service.ts` memperluas AuthService **dari @adins/integration** dan membentuk config dari environment.identityProviders serta URLConstant.env[issuer]. Implementasi internal introspect, penyimpanan token pada class dasar, maupun refresh token belum tersedia. AuthService lokal yang tercantum dalam AppModule adalah class lain. |
| Memilih peran | `src/app/shared/rolepick/rolepick.service.ts` memilih langsung jika tepat satu entri kantor dan satu role pada jalur default. Payload membawa OfficeCode, RoleCode, JobTitleCode, ModuleCode serta UserIdentityObj. LoginByRole atau LoginByRoleV2 dipilih menurut flag IAM. Untuk pilihan ganda, service mengirim data melalui MatDialogConfig ke RolepickComponent. `src/app/shared/rolepick/rolepick.component.ts` menginjeksi MAT_DIALOG_DATA. Perubahan role memiliki jalur UpdateTokenV2_1. |
| Sesi dan menu | Pada login-by-role, `src/app/shared/AdInsHelper.ts#StoreSession` menyalin Token ke Identity.Token, menyimpan cookie token, identitas, username dan business date, serta modul di localStorage. JWT disimpan pada cabang Identity_JWT string dan IAM nonaktif. Jalur LoginWithToken menulis cookie sendiri, sehingga detail kedua jalur perlu dibaca terpisah. RolePickService meminta GetAllActiveRefFormByRoleCodeAndModuleCode, membaca response[CommonConstant.ReturnObj] dengan nilai key persis ReturnObject di `src/app/shared/constant/CommonConstant.ts`, menyimpannya melalui key MENU, memancarkan change:user lalu menuju dashboard. |
| Guard aktif | `src/app/app-routing.module.ts` memasang AuthGuard pada FullLayoutComponent. `src/app/shared/auth/auth-guard.service.ts` mencatat PAGE, membaca UserAccess dan membandingkan token cookie dengan UserAccess.Token. Identitas hilang menolak aktivasi. Token berbeda juga memicu toast, event logout dan pembersihan cookie. AuthGuard2 di `src/app/shared/auth/auth-guard2.service.ts` tidak terpasang pada konfigurasi root tersebut. |
| Menu yang tampil | `src/app/shared/sidebar/sidebar.component.ts#ngOnInit` justru mulai dari ROUTES statis di `src/app/shared/sidebar/sidebar-routes.config.ts`. Pemanggilan setMenu() membaca MENU tersimpan. `src/app/layouts/full/full-layout.component.ts` memanggilnya ketika WatchRoleState bernilai true. Sidebar mengubah Params berupa Attr/Value menjadi query params saat navigasi. Menyimpan hasil API menu saja belum menentukan tampilan awal sidebar. |
| Batas otorisasi | `AdInsHelper.IsGrantAccess(formPath)` mencari kecocokan x.path dalam menu. Pencarian source aplikasi menemukannya pada definisi, tanpa call site aktif. Guard root di atas memvalidasi sesi. `src/assets/form-template/Roleformdetail.json` mendeklarasikan kondisi tombol Submit ketika listTemp.length GT 0. Ini bukti kondisi UI berbasis data. Tidak ditemukan matriks global per aksi/tombol atau bukti bahwa API backend memberlakukan aturan yang sama. |

**Perubahan identitas di tab lain.** `src/app/app.component.ts#ngOnInit` menangani change:user, user:logout dan visibilitychange. Saat tab aktif kembali, ia membandingkan isi cookie identitas dengan snapshot. Bila berubah, ia mencari tombol di .content-wrapper, menonaktifkan tombol tertentu, mencegat klik submit dan menawarkan refresh. Mekanisme ini terpisah dari hak akses role. Timeout diperiksa oleh `src/app/shared/AdInsHelper.ts#CheckSessionTimeout` terhadap LAST_ACCESS_TIME dan `AdInsConstant.TimeoutSession` di `src/app/shared/AdInstConstant.ts`.

### 3.3 Navigasi, halaman dinamis, dan tab

`src/app/app-routing.module.ts` mengarahkan path kosong tepat ke /Pages/Login. Cabang Full memakai runGuardsAndResolvers bernilai always. Cabang Content memuat halaman akun, dan wildcard terakhir merender NotFoundComponent. Router memakai onSameUrlNavigation bernilai reload. Tidak ditemukan konfigurasi resolve untuk pengambilan data di routing yang disertakan. Import PreloadAllModules ada tanpa pemasangan strategi preload di forRoot.

| Cabang | Target yang dapat dilacak |
|---|---|
| Full → BREAD/:page | `src/app/shared/routes/full-layout.routes.ts` memasang UcTemplateComponent dari package secara langsung. JSON mendeskripsikan halaman dan alias. Algoritme yang memetakan nilai :page ke berkas atau API, prioritas sumber, dan cache berada di luar kode yang tersedia. |
| Full → Dashboard, Integration | Child route dan data.title ada di `src/app/dashboard/dashboard-routing.module.ts` dan `src/app/integration/integration-routing.module.ts`. Integration/SendDailyMaster diperoleh dari nilai konstanta di `src/app/shared/PathConstant.ts`. |
| Full → komponen, full pages, error | Induk menggunakan loadChildren di full-layout.routes.ts. `src/app/components/ui-components-routing.module.ts` dan `src/app/pages/full-pages/full-pages-routing.module.ts` berisi array route kosong. Modul error memiliki routing sendiri di `src/app/error-page/error-page-routing.module.ts`. |
| Content → Pages | `src/app/shared/routes/content-layout.routes.ts` memuat ContentPagesModule. `src/app/pages/content-pages/content-pages-routing.module.ts` memetakan Login, pemilihan modul, change/request/reset password, dan PagesComponent. |
| Tab halaman template | `src/assets/form-template/ViewCustomerPersonal.json` berisi component[].tabs.tablist[].panel dengan content dan params. Tab Main Data meneruskan CustId ke ViewCustPersonalMainData. Data.title pada route dan label tab dapat dibuktikan terpisah. Pembentukan breadcrumb global tidak ditemukan di routing/layout yang disertakan. |

**Kontrak navigasi.** `src/app/shared/AdInsHelper.ts#RedirectUrl` menerima Angular Router atau NgxRouterService. Untuk Router, jika adapter telah diinisialisasi, ia mengubah query melalui createQueryParams. Untuk NgxRouterService, ia memanggil navigate(url, queryParams). Penerimanya memakai getQueryParams(params), terlihat pada constructor DailyMasterContinuousFormComponent. RedirectUrlView memakai Router secara langsung. Ikuti pasangan pengirim dan pembaca pada jalur yang dipilih.

### 3.4 HTTP dari klik pengguna sampai respons

**Contoh utuh yang dapat dilacak tanpa source package.** Lihat `src/app/integration/daily-master-continuous-form/daily-master-continuous-form.component.html`, `src/app/integration/daily-master-continuous-form/daily-master-continuous-form.component.ts`, `src/app/shared/constant/URLConstant.ts`, `src/assets/urlConstant.json` dan `src/app/shared/interceptor/httpconfig.interceptor.ts`.

1. Dari /Integration/SendDailyMaster, parameter Type menentukan field tanggal wajib. Form mengizinkan submit melalui `DateForm.valid && ReqForm()`.
2. ReqForm membaca getRawValue() sebagai RequestDateObj dan memanggil `http.post(URLConstant.SendMasterDailyToRabbitMq, reqDt, AdInsConstant.SpinnerOptions)`. URL dibentuk dari FoundationR3Url dan `/v1/Integration/SendMasterDailyToRabbitMq`. Source frontend membuktikan tujuan HTTP sampai batas itu. Proses di RabbitMQ berada di sisi server.
3. `AdInsConstant.SpinnerOptions` memberikan header IsLoading bernilai string true. Dalam mode default environment.ts, interceptor menampilkan spinner untuk header itu dan menambah penghitung. Dalam mode SpinnerOnHttpPost, kondisi show bergantung pada POST dan body.isLoading, sementara penghitung juga menghitung request lain kecuali URL i18n tertentu.
4. HttpConfigInterceptor memeriksa timeout, memodifikasi objek body dengan RequestDateTime dalam format yyyy-MM-dd, menambahkan AdInsKey dan Authorization Bearer jika tersedia, default Content-Type, Accept dan header lain. Bila belum ada UserAccess, cabang JWT juga mencoba authService.token?.AccessToken. Pencocokan regexAPI mengisi X-Version dan dapat menulis ulang path ke /v1 saat isCore tidak aktif. Ia menormalkan slash sebelum next.handle. Redirect akibat timeout tidak disertai return awal di cabang itu.
5. Pada HttpResponse dengan HeaderObj, kode menerima StatusCode 200, 001 dan 002. Status lain menampilkan toast, khusus 400 menampilkan tiap ErrorMessages[].Message bila ada. Cabang ini melakukan return kosong di map. HttpErrorResponse mendapat toast dan diteruskan lewat throwError. Konsumen harus membedakan kegagalan bisnis dan error HTTP. Tidak semua respons memiliki HeaderObj.
6. Jalur sukses daily master membaca **response['message']** untuk NGXToastrService.successMessage. finalize mengurangi counter sesuai mode, menghapus log akses halaman untuk POST, lalu menyembunyikan spinner saat counter nol. Urutan provider per injector dijelaskan di Fase 2. `src/app/shared/interceptor/logs.interceptor.ts` memperluas LoggingInterceptor dan menyediakan identity serta tiga path login. Arti penyaringan path di class induk belum bisa diverifikasi.

Diagram ini merangkum cabang respons pada HttpConfigInterceptor.intercept untuk submit daily master.

```mermaid
flowchart TD
    A["Submit form valid"] --> B["HttpClient.post dan interceptor"]
    B --> C{"Hasil request"}
    C -->|HttpResponse| D{"Status bisnis ditolak?"}
    C -->|HttpErrorResponse| E["Toast dan throwError"]
    D -->|Ya| F["Toast dan return kosong di map"]
    D -->|Tidak| G["Teruskan respons ke komponen"]
    G --> H["Toast sukses dari message"]
    E --> I["finalize mengelola counter spinner"]
    F --> I
    H --> I
```

**Implikasi untuk service wrapper.** Jalur aktif ini memakai Angular HttpClient langsung bersama URLConstant, opsi spinner dan interceptor. `src/app/shared/services/adIns.service.ts#AdInsService` menyediakan formValidate/scrollToError. Ia bukan transport wajib. Respons view lokal memakai returnObject, daily master memakai message, dan login memakai Identity/Token. Pertahankan kontrak tiap endpoint.
## Fase 4 · Pola inti beserta kontrak data

### 4.1 Form lokal, template-driven dan form deklaratif

| Pola | Kapan terlihat dan bagaimana validasi bekerja |
|---|---|
| Reactive Form lokal | DailyMasterContinuousFormComponent membuat DateForm via FormBuilder.group. Mode single memasang Validators.required pada RequestDt. Mode range memasangnya pada StartDt dan EndDt. Sesudah setValidators, komponen memanggil updateValueAndValidity. Di template, lib-uc-show-errors menerima control dan status submitted dari referensi form. Kode tidak menunjukkan pemeriksaan urutan StartDt ≤ EndDt. Bukti di pasangan berkas daily-master-continuous-form pada Fase 3.4. |
| Template-driven dalam kontrol gabungan | `src/app/shared/UserControl/lookupgeneric/lookupgeneric.component.ts` mengikat ControlContainer ke NgForm melalui viewProviders. HTML pasangannya memakai ngModelGroup, ngModel, required, status touched/dirty/submitted, dan pesan translate untuk field wajib. Parent memasok identifier serta parentForm. |
| Form berbasis JSON | `src/assets/form-template/Partialprepaymentrequestdetail.json` mendefinisikan component[].form.subsection.formInput. Field EffectiveDt memiliki Type DATE, IsRequired true, IsReadonly false dan atribut batas tanggal. Ada juga container dan customComponent. `src/app/app.module.ts` mengimpor UcformModule dan UcformarrayModule. Implementasi yang menerjemahkan setiap flag ke validator atau pesan berada di package. Tidak ada dasar untuk menyamakan semua ini dengan `@adins/form-engine` hanya karena dependency itu terpasang di manifest. |

Cuplikan aktual dari template daily master memperlihatkan siapa yang menentukan *kapan* pesan ditampilkan dan kontrol mana yang diperiksa.

```html
<lib-uc-show-errors [control]="DateForm.controls.RequestDt" [submit]="DateReqForm.submitted">
</lib-uc-show-errors>
```

**Jalur tulis deklaratif yang dapat diikuti.** Di `src/assets/form-template/Roleformdetail.json`, view meminta query bernama viewRefRole. Bagian addtotemp mendefinisikan roleRefFormTempPaging, keyProperty RefFormId, dan fromValue RefRoleId. Tombol Submit memiliki action.type function, target executor, alias saveListAuthForm, dan parameter bernama RefRoleId, listTemp, api, http, toastr, router.

```ts
this.setExecutor("saveListAuthForm", saveListAuthForm);
```

Baris tersebut ada di `src/app/shared/services/adins-executor.service.ts`. `src/app/app.module.ts` mengikat ExecutorService ke AdInsExecutorService. Fungsi `src/app/shared/function/role-function.ts#saveListAuthForm` memasangkan RefRoleId dengan setiap listTemp[i].RefFormId ke ListAuthFormObj, mengirim POST dengan SpinnerOptions, membaca response['message'], kemudian RedirectUrl ke CUSTOM_SYSTEM_SETTING_ROLE_FORM dengan RefRoleId. Parameter api pada JSON bernilai /v1/AuthForm/AddListAuthForm. Fungsi ini mengambil FoundationR3Url dari impor JSON statis. Yang dapat diuji dari source adalah kecocokan alias, parameter dan efek fungsi. Dispatch klik di dalam UcTemplateComponent belum terlihat.

### 4.2 Paging, sorting, filter dan view

**Kontrak template inquiry.** Pada `src/assets/form-template/AssetNegative.json`, component[].paging memilih environment FoundationR3Url dan apiVersion v1. pagingInput.querystring.name bernilai searchNegativeAsset. Kolom pertama memakai **tiga nama berbeda untuk tiga konsumen**.

| Tempat pada JSON | Nilai | Konsumen |
|---|---|---|
| component[].label / headerList[].label | Asset Type Name | Teks untuk pengguna |
| component[].name / headerList[].name | ATH.ASSET_TYPE_CODE | Nama filter dan kunci sort yang dideklarasikan |
| bodyList[].property | assetTypeName | Properti baris hasil untuk ditampilkan |

Dropdown ini mendeklarasikan sumber data FOU, path /v1/AssetType/GetListKeyValueActiveByCode dan filterPropName AC.ASSET_CATEGORY_CODE. `src/app/shared/model/uc-paging-obj.model.ts#UcPagingObj` menyediakan konfigurasi lain untuk konsumen UC, termasuk enviromentUrl (ejaan source), apiQryPaging, pagingJson, addCritInput, whereValue dan ListPageSize [10,20,50,100]. Default model menunjuk LocalHostBE + /v1 dan URLConstant.GetPagingObjectBySQL, yang bernilai /Generic/GetPagingObjectBySQL di `src/assets/urlConstant.json`. Model tersebut dan template inline adalah dua bentuk konfigurasi yang ditemukan. Source package diperlukan untuk memastikan body HTTP persis yang dibangkitkan lib-ucpaging dari masing-masing bentuk.

**Implementasi lokal yang memperlihatkan mekanismenya.**

1. `src/app/shared/search/search.component.ts#ngOnInit` menyusun apiUrl dari searchInput.enviromentUrl + apiQryPaging. initiateForm mengambil JSON di _url. Field dropdown dapat memperoleh opsi dari endpoint, dan field datepicker dapat menggunakan business date. searchClick mereset sort dan mengembalikan pageNow ke 1.
2. `SearchComponent.search` membentuk RequestCriteriaObj dengan pageNo, rowPerPage, orderBy dan criteria. Kontrol kosong dilewati. Pilihan dropdown selain All memakai restriction Eq. Nilai mengandung % memakai Like. Selain itu, data-restriction dapat menentukan operator. addCrit dari pemanggil atau searchInput.addCritInput digabungkan. Default includeCount dan includeData keduanya true di `src/app/shared/model/request-criteria-obj.model.ts`. queryString default di model ini string kosong. Jangan menyisipkan query bernama ke dalam contoh lokal tanpa memeriksa call site.
3. search() mengirim POST ke apiUrl lalu memancarkan `{response, pageNow}`. `src/app/shared/UserControl/ucgridview/ucgridview.component.ts#searchSort` mengganti arah saat kunci sama dan memanggil searchComp.search dengan order `{key, value}`. searchPagination mengirim permintaan baru sambil mempertahankan sort. `src/app/shared/UserControl/ucgridview/ucgridview.component.html` mengiterasi gridInput.resultData.data dan menampilkan item[body.property]. Footer lokal mengirim pageNow/pageSize, dan HTML-nya mengikat totalData ke collectionSize. Ini bukti sorting/paging meminta data server, tanpa akses ke SQL atau algoritme count di server.
4. Untuk **view detail lokal**, `src/app/shared/UserControl/viewgeneric/viewgeneric.component.ts#initiateForm` membaca konfigurasi subsection, mendekode query route, lalu melakukan POST per subsection ke mainInfoUrl. Jika ada querystring, ia mengisi whereQuery memakai Object.values(getList) dan mengirim objek pembungkus querystring. Jika tidak, ia mengirim getList langsung. Hasil response["returnObject"] disimpan pada indeks subsection. Template BREAD Roleformdetail memakai mainInfoPath dan querystring.name, sehingga struktur lokal mainInfoUrl tidak boleh disalin begitu saja ke skema BREAD.

**Untuk latihan QueryPaging/View Sepatu.** Saat mengganti teks kolom, telusuri label. Saat data kolom kosong, cocokkan bodyList.property dengan alias yang benar-benar dikembalikan API. Saat filter atau sort gagal, periksa name, querystring.name, environment dan versi endpoint. Pembedaan ini dapat diuji pada AssetNegative dan Roleformdetail di atas. Arsip frontend ini tidak menetapkan nama query, alias hasil, atau tabel SQL untuk Sepatu.

### 4.3 Lookup dan dua jenis dialog

Alur alamat berikut mencakup pemanggil, modal, event pilihan, dan perubahan form induk.

1. `src/app/shared/UserControl/ucAddress/ucAddress.component.html` mengirim lookupInput, parentForm serta identifier ke app-lookupgeneric. Event (lookup) terikat ke getLookup($event).
2. `src/app/shared/UserControl/lookupgeneric/lookupgeneric.component.ts#ngOnInit` memetakan urlJson, urlEnviPaging, urlQryPaging dan pagingJson ke inputObj, menyalin kriteria tambahan, lalu mengambil genericJson yang menentukan propertyName dan propertyId.
   Pada alamat, input aktual berasal dari GetRefZipcodePaging dan FoundationR3Url, dengan `src/assets/lookup/lookupZipcode.json`, `src/assets/form-setting/zipcodePaging.json`, serta `src/assets/form-setting/zipcodeGeneric.json`. File terakhir memetakan propertyName **dan** propertyId ke zipcode. Sumber binding ada di `src/app/shared/UserControl/ucAddress/ucAddress.component.ts`.
3. Tombol pencarian dalam `src/app/shared/UserControl/lookupgeneric/lookupgeneric.component.html` membuka ng-template dengan NgbModal. Isi modal adalah kontrak package yang terlihat langsung pada template berikut.

```html
<lib-ucpaging [searchObj]="inputObj" (select)="getSelect($event)"></lib-ucpaging>
```

4. getSelect menyimpan baris penuh ke jsonSelect, memetakan nameSelect dan idSelect, lalu memancarkan baris ke parent. `src/app/shared/UserControl/ucAddress/ucAddress.component.ts#getLookup` membaca areaCode1/2, phnArea, city, zipcodeNumber dan zipcode. Nama properti berasal dari respons pilihan. Perubahan alias pada query lookup dapat memutus pengisian form meskipun daftar masih tampil.
5. Untuk dialog pemilihan role, gunakan kontrak yang berbeda. `src/app/shared/rolepick/rolepick.service.ts#openDialog` memberi MatDialogConfig.data, membuka RolepickComponent dan mendengar afterClosed(). Pada cabang itu penutupan dialog memicu change:user. `src/app/shared/rolepick/rolepick.component.ts` menerima data melalui token MAT_DIALOG_DATA.

### 4.4 State, storage dan komunikasi

| Informasi | Pengirim → penerima | Detail yang menentukan perilaku |
|---|---|---|
| Hasil pencarian/pilihan | SearchComponent.result atau LookupgenericComponent.lookup → handler parent | EventEmitter membawa payload aktual. Pada lookup, payload adalah satu baris lengkap. Lihat search.component.ts dan lookupgeneric.component.ts di atas. |
| Perubahan role dalam shell | RolepickComponent → StorageService.set(WatchRoleState,true) → FullLayoutComponent.watch → SidebarComponent.setMenu dan NavbarComponent.setUser | `src/app/shared/services/StorageService.ts` menyimpan Map per key berisi ReplaySubject(1). set() menulis localStorage dan memancarkan nilai asli. watch() pertama dapat mengirim **string mentah** dari storage. remove/clear memancarkan null. setMenu mereset sinyal ke false. Lihat `src/app/layouts/full/full-layout.component.ts` dan `src/app/shared/sidebar/sidebar.component.ts`. |
| Identitas dan menu | AdInsHelper.SetCookie/SetLocalStorage → GetCookie/GetLocalStorage atau GetUserAccess | `src/app/shared/AdInsHelper.ts` membungkus nilai dengan EncryptString/DecryptString, bergantung pada key environment. StorageService tidak mendekode format ini. Gunakan pasangan writer/reader yang sama. |
| Context untuk package | Token AppContextService → ApplicationContextService | `src/app/shared/services/application-context.service.ts` menyediakan environment, authUser dari cookie helper, urlConstant, navConstant dan envConfig. `src/app/shared/services/adins-template.service.ts` menyuplai konfigurasi UcTemplateService, termasuk getCookie dan daftar alias environment. |
| Sinkronisasi identitas halaman | CustomEvent change:user / user:logout dan visibilitychange → AppComponent | `src/app/app.component.ts` merekam snapshot Identity di sessionStorage. Saat visibilitas kembali, pengecekan membaca cookie terbaru. Berbeda dari notifikasi RoleState dalam satu instance service. |

## Fase 5 · Panduan standar pengembangan

### 5.1 Penamaan dan kontrak

| Elemen | Standar untuk perubahan berikut | Dasar |
|---|---|---|
| File dan class baru | Gunakan nama fitur kebab-case, suffix .component.ts/.component.html, .module.ts atau -routing.module.ts, dan class PascalCase dengan suffix peran. Pertahankan path lama secara persis, termasuk huruf besar. | `src/app/integration/integration-routing.module.ts`, `src/app/integration/daily-master-continuous-form/daily-master-continuous-form.component.ts`, serta pengecualian aktual `src/app/shared/services/StorageService.ts` dan `src/app/shared/AdInstConstant.ts`. |
| Selector | Untuk komponen aplikasi pakai app- dan kebab-case. Untuk directive baru, atribut prefix app dan camelCase. Saat memasang UC gunakan selector yang terlihat pada template pemakai. | `tslint.json` memuat component-selector dan directive-selector. Template daily master memakai lib-uc-show-errors dan lib-ucSubsection. |
| Nama variabel dan properti wire | Gunakan nama lokal yang menjelaskan peran. Pertahankan casing persis pada batas data. JSON template memakai querystring, RequestCriteriaObj memakai queryString, DTO memakai RequestDt, sedangkan respons daily master dibaca melalui message. | `src/assets/form-template/AssetNegative.json`, `src/app/shared/model/request-criteria-obj.model.ts`, `src/app/shared/model/integration/request-date-obj.model.ts`, DailyMasterContinuousFormComponent.ReqForm. |
| Konstanta dan endpoint | Gunakan PathConstant untuk segmen, NavigationConstant untuk tujuan dan URLConstant untuk alamat API di jalur yang menggunakannya. Nama class AdInsConstant berbeda dari ejaan nama file AdInstConstant.ts. | `src/app/shared/PathConstant.ts`, `src/app/shared/NavigationConstant.ts`, `src/app/shared/constant/URLConstant.ts`, `src/app/shared/AdInstConstant.ts`. |

### 5.2 Yang wajib dipertahankan ketika memperluas jalur yang ada

- **Halaman BREAD.** Gunakan kontrak UcTemplateComponent dan konfigurasi halaman yang sesuai. Untuk action executor, samakan alias JSON, registrasi setExecutor, parameter, dan fungsi. Jangan membuat dispatcher kedua untuk action yang sudah dilayani. Rujukan: Roleformdetail.json, AdInsExecutorService dan saveListAuthForm pada Fase 4.1.
- **Inquiry dan lookup yang sudah memakai UC.** Pertahankan key query, nama filter/sort, properti data dan event pilihan. Manfaatkan lib-ucpaging milik `@adins/ucpaging` pada lookup yang sudah terhubung. Jangan menggantinya diam-diam dengan dependency tanpa scope atau grid lokal. Rujukan: `src/app/components/adins-module/adins.module.ts` dan template LookupgenericComponent.
- **Form fitur lokal.** Untuk pola daily master, pertahankan FormGroup sebagai sumber validitas dan berikan kontrol beserta submitted ke lib-uc-show-errors. Gunakan ngModelGroup/NgForm saat memperluas kontrol lama yang meminta parentForm seperti lookup alamat. Rujukan: Fase 4.1 dan 4.3.
- **Sesi dan navigasi.** Baca identitas melalui helper/context yang sama dengan penulisnya, dan decode query yang dikirim oleh safe URL melalui NgxRouterService. Rujukan: ApplicationContextService.authUser, AdInsHelper.RedirectUrl dan constructor DailyMasterContinuousFormComponent.
- **HTTP.** Gunakan endpoint dan client yang sudah mengikuti pipeline, serta SpinnerOptions jika interaksi membutuhkan indikator pada mode default. Hindari memasang ulang token, toast error bisnis dan spinner pada setiap submit. Bedakan opsi spinner umum dari opsi login yang secara eksplisit menambah withCredentials. Rujukan: AdInsConstant.SpinnerOptions, HttpConfigInterceptor dan RolePickService.openDialog.

Aturan ini berlaku saat memperluas kontrak terkait. Source sendiri mendukung halaman Angular khusus maupun halaman BREAD. Tidak ditemukan aturan repository yang mewajibkan setiap fitur melewati satu universal form atau HTTP wrapper.

### 5.3 Jebakan spesifik yang perlu diperiksa saat review

| Jebakan | Dampak dan tindakan review | Bukti |
|---|---|---|
| Mengedit file HTML yang namanya paling mirip | LoginPageComponent menunjuk login-page-new.component.html, dan RolepickComponent menunjuk rolepick-new.component.html. Ikuti templateUrl pada decorator. | `src/app/pages/content-pages/login/login-page.component.ts`, `src/app/shared/rolepick/rolepick.component.ts` |
| Menambah provider di setiap modul | Ada registrasi interceptor berulang dan urutan berbeda. Audit injector pemakai sebelum menambah provider. AppModule juga mencantumkan UcformModule dua kali. | `src/app/app.module.ts`, `src/app/components/adins-module/adins.module.ts`, `src/app/dashboard/dashboard.module.ts` |
| Mengikat fitur pada alamat deployment yang salah | Bedakan endpoint absolut, path relatif, impor JSON statis serta getter config runtime. Cek ketersediaan alias dan perhatikan default LocalHostBE ketika memilih model paging/view. | `src/app/shared/constant/URLConstant.ts`, `src/app/shared/function/role-function.ts`, `src/app/shared/model/uc-view-generic-obj.model.ts`, UcPagingObj |
| Menyamakan keberadaan template dengan fitur aktif | Route BREAD tersedia, tetapi pemilihan sumber template ada di package. Beberapa aset meminta customComponent. Impor module pada AdinsTemplateService dikomentari dan barrel lokal kosong. Verifikasi registrasi extension yang dipakai sebelum mengandalkan customComponent. | `src/assets/form-template/Partialprepaymentrequestdetail.json`, `src/app/shared/services/adins-template.service.ts`, `src/app/form-template/index.ts` |
| Menafsirkan klik tersembunyi sebagai izin backend | Guard memeriksa identitas, sidebar memiliki sumber menu statis, dan tombol contoh punya kondisi data. Pastikan hak operasi melalui kontrak API terkait sebelum menyatakan aksi terbatas per role. | AuthGuard.authenticated, SidebarComponent.ngOnInit, Roleformdetail.json |
| Menyalin penyimpanan credential dan log mentah | LoginPageComponent.onSubmit menulis objek berisi Username dan Password ke localStorage AuthObj serta mencatat respons login. HttpConfigInterceptor juga mencetak request/body. Jangan teruskan pola tersebut ke fitur atau log baru. | `src/app/pages/content-pages/login/login-page.component.ts`, `src/app/shared/interceptor/httpconfig.interceptor.ts` |
| Mengandalkan error callback untuk semua kegagalan | Error bisnis dapat berakhir dengan return kosong di map. Periksa bentuk sukses yang dipakai sebelum membaca message atau returnObject. | HttpConfigInterceptor.intercept dan DailyMasterContinuousFormComponent.ReqForm |
| Mengabaikan masa hidup subscription | AppComponent membuat subscription router.events di dalam visibilitychange. FullLayoutComponent menyimpan hasil subscribe, lalu memanggil next/complete pada ngOnDestroy. Saat membuat listener baru, simpan dan lepaskan subscription/listener yang sebenarnya agar tidak menumpuk. | `src/app/app.component.ts`, `src/app/layouts/full/full-layout.component.ts` |
| Mengganti mode form atau jenis storage tanpa memperbarui state | Daily master menambah validator sesuai Type tanpa menghapus validator dari mode sebelumnya jika Type berganti pada instance yang sama. StorageService.watch dapat mengembalikan string saat rehidrasi meski set semula mengirim boolean. Uji perpindahan mode dan pemuatan ulang pada fitur yang memakainya. | DailyMasterContinuousFormComponent.constructor, StorageService.watch/set |
| Mengasumsikan semua API generik sepakat pada casing dan urutan | ViewgenericComponent membentuk whereQuery memakai Object.values dari query params. Nama properti kolom hasil, identifier, urutan parameter, dan envelope respons harus cocok dengan query tujuan. | `src/app/shared/UserControl/viewgeneric/viewgeneric.component.ts`, `src/assets/form-template/AssetNegative.json` |

**Kesiapan pengembangan.** Saya siap menerima instruksi fitur berikutnya berdasarkan standar dan referensi di atas. Untuk perubahan yang menyentuh implementasi internal package atau SQL query baru, bukti berikutnya yang diperlukan adalah deklarasi/source versi terkunci atau kontrak backend dari query yang dituju.
