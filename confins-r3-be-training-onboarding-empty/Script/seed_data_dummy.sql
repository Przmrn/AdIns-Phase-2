-- =====================================================================
-- SEEDER DATA DUMMY - Core System Mini Multifinance (Exam Phase 2 Ammar)
-- =====================================================================
-- Target database  : PostgreSQL "exam_ammar" (localhost:5432, user postgres)
--                    sesuai ConnectionStrings:PostgreSql di appsettings.json.
-- Prasyarat        : skema tabel sudah ada (EF Core migration 20261215044649
--                    InitialMigration sudah pernah dijalankan/dibuat API).
--                    Script ini HANYA mengisi data, tidak membuat tabel.
--
-- PERINGATAN       : script ini melakukan TRUNCATE ... RESTART IDENTITY
--                    CASCADE ke seluruh tabel aplikasi, lalu mengisi ulang
--                    dari nol. Data testing yang sudah ada akan HILANG.
--                    Jalankan hanya di database development/lokal.
--
-- Cara menjalankan :
--   psql (PowerShell):
--     $env:PGPASSWORD = "postgres"
--     & "C:\Program Files\PostgreSQL\18\bin\psql.exe" `
--         -h localhost -U postgres -d exam_ammar `
--         -v ON_ERROR_STOP=1 -f .\seed_data_dummy.sql
--   atau paste seluruh isi file ini ke Query Tool pgAdmin.
--
-- Catatan_file_lama: Script/productmanagement.sql adalah sisa template
--                    onboarding (tabel category/product/order_h/dst) dan
--                    TIDAK dipakai oleh skema exam saat ini. Jangan dipakai.
-- =====================================================================
-- SKENARIO YANG DISEED
-- ---------------------------------------------------------------------
-- Master (wajib ada agar fitur jalan):
--   SALES_PERSON      4 row  -> lookup pada Add Agreement (1.2)
--   REF_ASSET_MASTER  9 row  -> lookup Step 2 Asset (1.4). Kategori
--                               ELEKTRONIK/MOBIL/MOTOR mengikuti sheet DP
--                               di RF_DP_Ammar.xlsx. 1 row non-aktif untuk
--                               menguji filter is_active = true.
--   BUSINESS_DT       1 row  -> "tanggal hari ini" sistem (diambil MAX).
--   GENERAL_SETTINGS  1 row  -> LC_RATE = 0.005 (0,5%/hari, sesuai FSD 3.2;
--                               ubah di sini bila ingin 0.001 seperti
--                               data testing saat ini).
--   MASTER_SEQUENCE   AGRMNT_NO & DEBTOR_NO, seq_no = jumlah terakhir
--                     yang di-seed agar nomor dari aplikasi tidak bentrok.
--
-- Agreement (sesuai ContractStat di CommonConstant):
--   A1 NEW   skeleton baru dari Add Agreement, belum Step 1 (debtor NULL)
--   A2 NEW   sudah Step 1+2 (debtor + asset TV, OTR terisi), belum finansial.
--            Siap lanjut diuji Step 3: TV Rp4.000.000, tenor 6-12 ->
--            aturan DP maks 30% (<= Rp1.200.000); tenor 24 -> min 10%.
--   A3 PAP   finansial lengkap (Motor, tenor 12), siap Credit Approval (1.6)
--   A4 REJ   pernah PAP lalu ditolak, tanpa INST_SCHDL
--   A5 LIVE  sehat: 2 angsuran lunas, cicilan berikutnya jatuh tempo hari
--            ini (masih dalam grace) -> tampil di Agreement Management (2.1)
--   A6 LIVE  menunggak: 2 lunas, 2+ belum bayar, ada COL_ACTIVITY Failed
--            -> tampil di Collection Paging (3.1)
--   A7 LIVE  menunggak lagi setelah cicilan 2-3 dilunasi via Collection
--            Success (ada PAY_HIST alokasi INST_AMT + LC, INST_SCHDL.LC_AMT
--            terisi), cicilan 5-6 menunggak
--   A8 RRD   tenor 6 bulan lunas semua, OS principal/interest = 0
--
-- Konsistensi finansial mengikuti rumus backend (flat, AgrmntTrService):
--   NTF      = OTR - DownpaymentAmt
--   OsInterest awal = NTF * InterestRate/100 * Tenor/12
--   InstAmt  = (NTF + OsInterest) / Tenor
--   per bulan: Principal = NTF/Tenor, Interest = OsInterest/Tenor (dibulatkan)
--   OTR = jumlah AssetPrice seluruh AGRMNT_ASSET milik agreement tsb
--   DP semua agreement lengkap di bawah sudah memenuhi batas rule
--   RF_DP_Ammar.xlsx untuk kategori/tenor/OTR masing-masing.
-- =====================================================================

DO $$
DECLARE
    v_user        CONSTANT text := 'seeder';
    v_now         CONSTANT timestamp := NOW();
    v_integrity   CONSTANT text := '100';
    v_business_dt CONSTANT date := DATE '2026-12-18';
    v_lc_rate     numeric;

    -- SalesPerson
    sp1 bigint; sp2 bigint; sp3 bigint; sp4 bigint;
    -- RefAssetMaster
    a_tv bigint; a_kulkas bigint; a_mesin_cuci bigint;
    a_beat bigint; a_nmax bigint; a_vario bigint;
    a_avanza bigint; a_brio bigint; a_innova bigint;
    -- Debtor
    d1 bigint; d2 bigint; d3 bigint; d4 bigint; d5 bigint; d6 bigint; d7 bigint;
    -- Agrmnt
    ag1 bigint; ag2 bigint; ag3 bigint; ag4 bigint;
    ag5 bigint; ag6 bigint; ag7 bigint; ag8 bigint;

    -- Variabel hitung finansial (dipakai ulang per skenario)
    v_dt       date;
    v_otr      numeric; v_dp numeric; v_ntf numeric;
    v_tenor    int;     v_rate numeric;
    v_osint    numeric; v_inst numeric;
    v_prin     numeric; v_intamt numeric;
    v_seq      int;     v_due date;
    v_paid     numeric; v_lc_amt numeric;
    v_pay_h_id bigint;
    -- Khusus skenario collection success (A7)
    v_col_dt          date := DATE '2026-09-27';
    v_col_inst_total  numeric := 0;
    v_col_lc_total    numeric := 0;
BEGIN
    -- Kosongkan semua tabel aplikasi dan reset identity sequence ke 1
    TRUNCATE TABLE
        pay_hist_d, pay_hist_h, col_activity, inst_schdl,
        agrmnt_asset, agrmnt, debtor,
        ref_asset_master, sales_person,
        business_dt, general_settings, master_sequence
    RESTART IDENTITY CASCADE;

    -- =================================================================
    -- MASTER DATA
    -- =================================================================

    -- BUSINESS_DT: "hari ini" versi sistem (diambil MAX oleh backend)
    INSERT INTO business_dt (business_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (v_business_dt, v_user, v_user, v_now, v_now, v_integrity);

    -- GENERAL_SETTINGS: LC_RATE per hari = 5/1000 = 0,5% dari InstAmt
    INSERT INTO general_settings (lc_rate, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('0.005', v_user, v_user, v_now, v_now, v_integrity);

    SELECT lc_rate::numeric INTO v_lc_rate FROM general_settings LIMIT 1;

    -- SALES_PERSON (lookup Add Agreement)
    INSERT INTO sales_person (sales_person_name, sales_nik, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Budi Santoso',  'NIK0000001', v_user, v_user, v_now, v_now, v_integrity) RETURNING sales_person_id INTO sp1;
    INSERT INTO sales_person (sales_person_name, sales_nik, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Dewi Lestari',  'NIK0000002', v_user, v_user, v_now, v_now, v_integrity) RETURNING sales_person_id INTO sp2;
    INSERT INTO sales_person (sales_person_name, sales_nik, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Andi Pratama',  'NIK0000003', v_user, v_user, v_now, v_now, v_integrity) RETURNING sales_person_id INTO sp3;
    INSERT INTO sales_person (sales_person_name, sales_nik, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Siti Rahayu',   'NIK0000004', v_user, v_user, v_now, v_now, v_integrity) RETURNING sales_person_id INTO sp4;

    -- REF_ASSET_MASTER (lookup Step 2; kategori mengikuti RF_DP_Ammar.xlsx)
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('TV LED 43 Inch', 'ELEKTRONIK', 4000000, TRUE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_tv;
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Kulkas 2 Pintu', 'ELEKTRONIK', 6500000, TRUE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_kulkas;
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Mesin Cuci Front Loading', 'ELEKTRONIK', 7500000, TRUE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_mesin_cuci;
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Honda Beat 110', 'MOTOR', 18500000, TRUE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_beat;
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Yamaha NMAX 155', 'MOTOR', 32000000, TRUE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_nmax;
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Honda Vario 160 (stok habis)', 'MOTOR', 26000000, FALSE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_vario;
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Toyota Avanza 1.3 G', 'MOBIL', 185000000, TRUE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_avanza;
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Honda Brio Satya', 'MOBIL', 165000000, TRUE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_brio;
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Toyota Innova Zenix', 'MOBIL', 580000000, TRUE, v_user, v_user, v_now, v_now, v_integrity) RETURNING ref_asset_master_id INTO a_innova;

    -- =================================================================
    -- DEBTOR (DebtorNo: CUST + 5 digit, sesuai GenerateDebtorNo backend)
    -- =================================================================
    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00001', 'Rizky Ramadhan', '3171011205900001', 'Jl. Kenanga No. 8', 'Jakarta Pusat', '10640', 8500000, '081298765432', 'rizky.ramadhan@example.com', 3, 5, 'Cempaka Putih Barat', 'Cempaka Putih', DATE '1990-05-12', 'M', 'Karyawan Swasta', v_user, v_user, v_now, v_now, v_integrity) RETURNING debtor_id INTO d1;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00002', 'Maya Kusuma', '3275014803950002', 'Jl. Anggrek No. 21', 'Depok', '16415', 7200000, '081377788899', 'maya.kusuma@example.com', 2, 7, 'Sukamaju', 'Cilodong', DATE '1995-03-08', 'F', 'Guru', v_user, v_user, v_now, v_now, v_integrity) RETURNING debtor_id INTO d2;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00003', 'Fajar Nugroho', '3578010107880003', 'Jl. Melati No. 3', 'Surabaya', '60271', 15000000, '085277788899', 'fajar.nugroho@example.com', 4, 2, 'Sawahan', 'Wonokromo', DATE '1988-01-01', 'M', 'Wiraswasta', v_user, v_user, v_now, v_now, v_integrity) RETURNING debtor_id INTO d3;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00004', 'Andi Wijaya', '3174021703910004', 'Jl. Sudirman Kav. 5', 'Jakarta Pusat', '10210', 18000000, '081312345678', 'andi.wijaya@example.com', 1, 1, 'Bendungan Hilir', 'Tanah Abang', DATE '1991-02-17', 'M', 'Karyawan Bank', v_user, v_user, v_now, v_now, v_integrity) RETURNING debtor_id INTO d4;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00005', 'Dewi Anggraini', '3275055506920005', 'Jl. Asia Afrika No. 19', 'Tangerang', '15143', 9800000, '081988877766', 'dewi.anggraini@example.com', 5, 3, 'Panunggangan', 'Pinang', DATE '1992-06-15', 'F', 'Perawat', v_user, v_user, v_now, v_now, v_integrity) RETURNING debtor_id INTO d5;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00006', 'Bambang Sutrisno', '3171052003850006', 'Jl. Gatot Subroto No. 77', 'Jakarta Selatan', '12950', 11000000, '082144556677', 'bambang.sutrisno@example.com', 6, 9, 'Kuningan Timur', 'Setiabudi', DATE '1985-05-20', 'M', 'Supervisor Gudang', v_user, v_user, v_now, v_now, v_integrity) RETURNING debtor_id INTO d6;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00007', 'Ratna Sari', '3578016112960007', 'Jl. Diponegoro No. 14', 'Surabaya', '60264', 6500000, '087788990011', 'ratna.sari@example.com', 2, 4, 'Dr. Soetomo', 'Tegalsari', DATE '1996-12-21', 'F', 'Admin Kantor', v_user, v_user, v_now, v_now, v_integrity) RETURNING debtor_id INTO d7;

    -- =================================================================
    -- A1 - NEW skeleton (hasil Add Agreement, belum ada debtor/asset)
    -- AgrmntNo = 'AGR' + yyyyMMdd(AgrmntDt) + 5 digit sequence
    -- =================================================================
    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, agrmnt_dt, contract_stat, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (NULL, sp1, 'AGR2026121800001', DATE '2026-12-18', 'NEW', 0, 0, 3, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING agrmnt_id INTO ag1;

    -- =================================================================
    -- A2 - NEW sudah Step 1 (debtor) + Step 2 (asset), finansial masih NULL
    -- =================================================================
    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, otr_amt, agrmnt_dt, contract_stat, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (d1, sp2, 'AGR2026121700002', 4000000, DATE '2026-12-17', 'NEW', 0, 0, 5, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING agrmnt_id INTO ag2;

    INSERT INTO agrmnt_asset (agrmnt_id, ref_asset_master_id, asset_detail_info, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag2, a_tv, 'SN panel TV-2026-001, garansi 2 tahun', v_user, v_user, v_now, v_now, v_integrity);

    -- =================================================================
    -- A3 - PAP: finansial lengkap, siap diuji di halaman Credit Approval.
    -- Motor Honda Beat Rp18.500.000, DP 20% (rule MOTOR tenor 6-24: min 15%)
    -- =================================================================
    v_dt := DATE '2026-12-15'; v_otr := 18500000; v_dp := 3700000; v_tenor := 12; v_rate := 12;
    v_ntf   := v_otr - v_dp;
    v_osint := round(v_ntf * v_rate / 100 * v_tenor / 12, 2);
    v_inst  := round((v_ntf + v_osint) / v_tenor, 2);

    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (d2, sp3, 'AGR2026121500003', v_ntf, v_dp, v_tenor, v_rate, v_inst, v_dt, 'PAP', v_otr, v_ntf, v_osint, 3, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING agrmnt_id INTO ag3;

    INSERT INTO agrmnt_asset (agrmnt_id, ref_asset_master_id, asset_detail_info, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag3, a_beat, 'B 4321 KZR / Mesin 110cc', v_user, v_user, v_now, v_now, v_integrity);

    -- =================================================================
    -- A4 - REJ: finansial lengkap lalu ditolak approval, tanpa INST_SCHDL.
    -- ELEKTRONIK (termahal = Kulkas) tenor 24, DP 20% (rule: min 10%)
    -- =================================================================
    v_dt := DATE '2026-12-08'; v_otr := 4000000 + 6500000; v_dp := 2100000; v_tenor := 24; v_rate := 10;
    v_ntf   := v_otr - v_dp;
    v_osint := round(v_ntf * v_rate / 100 * v_tenor / 12, 2);
    v_inst  := round((v_ntf + v_osint) / v_tenor, 2);

    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (d3, sp4, 'AGR2026120800004', v_ntf, v_dp, v_tenor, v_rate, v_inst, v_dt, 'REJ', v_otr, v_ntf, v_osint, 2, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING agrmnt_id INTO ag4;

    INSERT INTO agrmnt_asset (agrmnt_id, ref_asset_master_id, asset_detail_info, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag4, a_tv, 'SN panel TV-2026-002', v_user, v_user, v_now, v_now, v_integrity),
           (ag4, a_kulkas, 'Kulkas inverter, garansi kompresor 5 tahun', v_user, v_user, v_now, v_now, v_integrity);

    -- =================================================================
    -- A5 - LIVE sehat: cicilan 1-2 lunas via Payment Receive,
    -- cicilan 3 jatuh tempo hari ini (masih dalam grace 5 hari).
    -- =================================================================
    v_dt := DATE '2026-09-18'; v_otr := 32000000; v_dp := 6400000; v_tenor := 12; v_rate := 12;
    v_ntf   := v_otr - v_dp;
    v_osint := round(v_ntf * v_rate / 100 * v_tenor / 12, 2);
    v_inst  := round((v_ntf + v_osint) / v_tenor, 2);
    v_prin  := round(v_ntf / v_tenor, 2);
    v_intamt:= round(v_osint / v_tenor, 2);

    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (d4, sp1, 'AGR2026091800005', v_ntf, v_dp, v_tenor, v_rate, v_inst, v_dt, 'LIVE', v_otr, v_ntf, v_osint, 5, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING agrmnt_id INTO ag5;

    INSERT INTO agrmnt_asset (agrmnt_id, ref_asset_master_id, asset_detail_info, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag5, a_nmax, 'B 7788 TJR / Mesin 155cc', v_user, v_user, v_now, v_now, v_integrity);

    FOR v_seq IN 1..v_tenor LOOP
        v_due  := (v_dt + make_interval(months => v_seq))::date;
        v_paid := CASE WHEN v_seq <= 2 THEN v_inst ELSE 0 END;
        INSERT INTO inst_schdl (agrmnt_id, inst_seq_no, principal_amt, interest_amt, inst_amt, inst_paid_amt, lc_amt, inst_due_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (ag5, v_seq, v_prin, v_intamt, v_inst, v_paid, 0, v_due, v_user, v_user, v_now, v_now, v_integrity);
    END LOOP;

    -- Riwayat pembayaran cicilan 1-2 (alokasi INST_AMT, dibayar tepat jatuh tempo)
    FOR v_seq IN 1..2 LOOP
        v_due := (v_dt + make_interval(months => v_seq))::date;
        INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (ag5, v_due, v_due, v_inst, v_user, v_user, v_now, v_now, v_integrity) RETURNING pay_hist_h_id INTO v_pay_h_id;
        INSERT INTO pay_hist_d (pay_hist_h_id, inst_seq_no, payment_allocation, amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (v_pay_h_id, v_seq, 'INST_AMT', v_inst, v_user, v_user, v_now, v_now, v_integrity);
    END LOOP;

    -- Outstanding dikurangi porsi flat cicilan yang sudah lunas (2 cicilan)
    UPDATE agrmnt
       SET os_principal_amt = v_ntf - 2 * v_prin,
           os_interest_amt  = v_osint - 2 * v_intamt
     WHERE agrmnt_id = ag5;

    -- =================================================================
    -- A6 - LIVE menunggak: cicilan 1-2 lunas, cicilan 3-4 belum bayar
    -- (lewat grace 3 hari) -> masuk Collection Paging.
    -- MOBIL Brio Rp165.000.000, DP 30% (rule MOBIL tenor 24-36: min 30%)
    -- =================================================================
    v_dt := DATE '2026-08-18'; v_otr := 165000000; v_dp := 49500000; v_tenor := 24; v_rate := 9;
    v_ntf   := v_otr - v_dp;
    v_osint := round(v_ntf * v_rate / 100 * v_tenor / 12, 2);
    v_inst  := round((v_ntf + v_osint) / v_tenor, 2);
    v_prin  := round(v_ntf / v_tenor, 2);
    v_intamt:= round(v_osint / v_tenor, 2);

    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (d5, sp2, 'AGR2026081800006', v_ntf, v_dp, v_tenor, v_rate, v_inst, v_dt, 'LIVE', v_otr, v_ntf, v_osint, 3, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING agrmnt_id INTO ag6;

    INSERT INTO agrmnt_asset (agrmnt_id, ref_asset_master_id, asset_detail_info, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag6, a_brio, 'B 1234 MTX / No. rangka MH2DD123456', v_user, v_user, v_now, v_now, v_integrity);

    FOR v_seq IN 1..v_tenor LOOP
        v_due  := (v_dt + make_interval(months => v_seq))::date;
        v_paid := CASE WHEN v_seq <= 2 THEN v_inst ELSE 0 END;
        INSERT INTO inst_schdl (agrmnt_id, inst_seq_no, principal_amt, interest_amt, inst_amt, inst_paid_amt, lc_amt, inst_due_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (ag6, v_seq, v_prin, v_intamt, v_inst, v_paid, 0, v_due, v_user, v_user, v_now, v_now, v_integrity);
    END LOOP;

    FOR v_seq IN 1..2 LOOP
        v_due := (v_dt + make_interval(months => v_seq))::date;
        INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (ag6, v_due, v_due, v_inst, v_user, v_user, v_now, v_now, v_integrity) RETURNING pay_hist_h_id INTO v_pay_h_id;
        INSERT INTO pay_hist_d (pay_hist_h_id, inst_seq_no, payment_allocation, amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (v_pay_h_id, v_seq, 'INST_AMT', v_inst, v_user, v_user, v_now, v_now, v_integrity);
    END LOOP;

    UPDATE agrmnt
       SET os_principal_amt = v_ntf - 2 * v_prin,
           os_interest_amt  = v_osint - 2 * v_intamt
     WHERE agrmnt_id = ag6;

    -- Dua kali kunjungan collector gagal (amount NULL, sesuai alur Failed)
    INSERT INTO col_activity (agrmnt_id, activity_dt, activity_result, notes, lc_amt, total_paid_amt, inst_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag6, TIMESTAMP '2026-11-25 10:00:00', 'Failed', 'Telepon tidak aktif, kunjungan ke alamat debitur belum bertemu debitur.', NULL, NULL, NULL, v_user, v_user, v_now, v_now, v_integrity),
           (ag6, TIMESTAMP '2026-12-05 14:30:00', 'Failed', 'Debitur tidak ada di rumah, tetangga menyatakan sedang keluar kota.', NULL, NULL, NULL, v_user, v_user, v_now, v_now, v_integrity);

    -- =================================================================
    -- A7 - LIVE menunggak lagi setelah lunas via Collection.
    -- Cerita: cicilan 1 lunas normal; cicilan 2-3 menunggak lalu dilunasi
    -- via Collection Success tgl 2026-09-27 (LC per cicilan dihitung dari
    -- due date s.d. tanggal tersebut); cicilan 4 lunas normal; cicilan
    -- 5-6 menunggak sekarang.
    -- ELEKTRONIK Rp11.500.000, DP 25% (rule tenor 12 OTR > 5jt: min 10%)
    -- =================================================================
    v_dt := DATE '2026-06-18'; v_otr := 4000000 + 7500000; v_dp := 2875000; v_tenor := 12; v_rate := 10;
    v_ntf   := v_otr - v_dp;
    v_osint := round(v_ntf * v_rate / 100 * v_tenor / 12, 2);
    v_inst  := round((v_ntf + v_osint) / v_tenor, 2);
    v_prin  := round(v_ntf / v_tenor, 2);
    v_intamt:= round(v_osint / v_tenor, 2);

    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (d6, sp3, 'AGR2026061800007', v_ntf, v_dp, v_tenor, v_rate, v_inst, v_dt, 'LIVE', v_otr, v_ntf, v_osint, 2, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING agrmnt_id INTO ag7;

    INSERT INTO agrmnt_asset (agrmnt_id, ref_asset_master_id, asset_detail_info, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag7, a_tv, 'SN panel TV-2026-003', v_user, v_user, v_now, v_now, v_integrity),
           (ag7, a_mesin_cuci, 'Mesin cuci front loading 8kg, garansi motor 10 tahun', v_user, v_user, v_now, v_now, v_integrity);

    FOR v_seq IN 1..v_tenor LOOP
        v_due := (v_dt + make_interval(months => v_seq))::date;
        IF v_seq = 1 OR v_seq = 4 THEN
            v_paid := v_inst; v_lc_amt := 0;
        ELSIF v_seq = 2 OR v_seq = 3 THEN
            -- LC cicilan ini = hari telat s.d. tgl collection * LC_RATE * InstAmt
            v_lc_amt := round((v_col_dt - v_due) * v_lc_rate * v_inst, 2);
            v_paid := v_inst;
            v_col_inst_total := v_col_inst_total + v_inst;
            v_col_lc_total   := v_col_lc_total + v_lc_amt;
        ELSE
            v_paid := 0; v_lc_amt := 0;
        END IF;
        INSERT INTO inst_schdl (agrmnt_id, inst_seq_no, principal_amt, interest_amt, inst_amt, inst_paid_amt, lc_amt, inst_due_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (ag7, v_seq, v_prin, v_intamt, v_inst, v_paid, v_lc_amt, v_due, v_user, v_user, v_now, v_now, v_integrity);
    END LOOP;

    -- Pembayaran normal cicilan 1 dan 4 via Payment Receive
    FOREACH v_seq IN ARRAY ARRAY[1, 4] LOOP
        v_due := (v_dt + make_interval(months => v_seq))::date;
        INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (ag7, v_due, v_due, v_inst, v_user, v_user, v_now, v_now, v_integrity) RETURNING pay_hist_h_id INTO v_pay_h_id;
        INSERT INTO pay_hist_d (pay_hist_h_id, inst_seq_no, payment_allocation, amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (v_pay_h_id, v_seq, 'INST_AMT', v_inst, v_user, v_user, v_now, v_now, v_integrity);
    END LOOP;

    -- Satu header collection untuk cicilan 2-3: detail INST_AMT + LC per cicilan
    INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag7, v_col_dt, v_col_dt, v_col_inst_total + v_col_lc_total, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING pay_hist_h_id INTO v_pay_h_id;

    FOREACH v_seq IN ARRAY ARRAY[2, 3] LOOP
        v_due    := (v_dt + make_interval(months => v_seq))::date;
        v_lc_amt := round((v_col_dt - v_due) * v_lc_rate * v_inst, 2);
        INSERT INTO pay_hist_d (pay_hist_h_id, inst_seq_no, payment_allocation, amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (v_pay_h_id, v_seq, 'INST_AMT', v_inst, v_user, v_user, v_now, v_now, v_integrity),
               (v_pay_h_id, v_seq, 'LC', v_lc_amt, v_user, v_user, v_now, v_now, v_integrity);
    END LOOP;

    -- Riwayat collection: 1x Failed lalu 1x Success (melunasi cicilan 2-3 + LC)
    INSERT INTO col_activity (agrmnt_id, activity_dt, activity_result, notes, lc_amt, total_paid_amt, inst_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag7, TIMESTAMP '2026-09-10 09:00:00', 'Failed', 'Debitur janji bayar minggu depan, belum ada pembayaran.', NULL, NULL, NULL, v_user, v_user, v_now, v_now, v_integrity),
           (ag7, TIMESTAMP '2026-09-27 11:15:00', 'Success', 'Debitur melunasi cicilan tertunggak beserta denda di tempat.', v_col_lc_total, v_col_inst_total + v_col_lc_total, v_col_inst_total, v_user, v_user, v_now, v_now, v_integrity);

    -- Outstanding: 4 cicilan lunas (1 normal + 2 collection + 1 normal)
    UPDATE agrmnt
       SET os_principal_amt = v_ntf - 4 * v_prin,
           os_interest_amt  = v_osint - 4 * v_intamt
     WHERE agrmnt_id = ag7;

    -- =================================================================
    -- A8 - RRD: tenor 6 lunas semua. Disisipkan langsung pada state akhir
    -- (ContractStat RRD, outstanding 0), sama seperti hasil pembayaran
    -- cicilan terakhir pada PaymentTrService.
    -- ELEKTRONIK Kulkas Rp6.500.000, DP 20% (rule tenor 6 OTR > 5jt: min 10%)
    -- =================================================================
    v_dt := DATE '2026-06-18'; v_otr := 6500000; v_dp := 1300000; v_tenor := 6; v_rate := 10;
    v_ntf   := v_otr - v_dp;
    v_osint := round(v_ntf * v_rate / 100 * v_tenor / 12, 2);
    v_inst  := round((v_ntf + v_osint) / v_tenor, 2);
    v_prin  := round(v_ntf / v_tenor, 2);
    v_intamt:= round(v_osint / v_tenor, 2);

    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (d7, sp4, 'AGR2026061800008', v_ntf, v_dp, v_tenor, v_rate, v_inst, v_dt, 'RRD', v_otr, 0, 0, 3, v_user, v_user, v_now, v_now, v_integrity)
    RETURNING agrmnt_id INTO ag8;

    INSERT INTO agrmnt_asset (agrmnt_id, ref_asset_master_id, asset_detail_info, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (ag8, a_kulkas, 'Kulkas inverter, SN-KK-2026-008', v_user, v_user, v_now, v_now, v_integrity);

    FOR v_seq IN 1..v_tenor LOOP
        v_due := (v_dt + make_interval(months => v_seq))::date;
        INSERT INTO inst_schdl (agrmnt_id, inst_seq_no, principal_amt, interest_amt, inst_amt, inst_paid_amt, lc_amt, inst_due_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (ag8, v_seq, v_prin, v_intamt, v_inst, v_inst, 0, v_due, v_user, v_user, v_now, v_now, v_integrity);

        INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (ag8, v_due, v_due, v_inst, v_user, v_user, v_now, v_now, v_integrity) RETURNING pay_hist_h_id INTO v_pay_h_id;
        INSERT INTO pay_hist_d (pay_hist_h_id, inst_seq_no, payment_allocation, amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
        VALUES (v_pay_h_id, v_seq, 'INST_AMT', v_inst, v_user, v_user, v_now, v_now, v_integrity);
    END LOOP;

    -- =================================================================
    -- MASTER_SEQUENCE: lanjutkan dari nomor terakhir yang di-seed
    -- (AGR...0008 dan CUST00007), generator aplikasi akan increment dulu
    -- sebelum dipakai, jadi nomor berikutnya = 0009 / CUST00008.
    -- =================================================================
    INSERT INTO master_sequence (master_seq_code, seq_no, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('AGRMNT_NO', 8, v_user, v_user, v_now, v_now, v_integrity),
           ('DEBTOR_NO', 7, v_user, v_user, v_now, v_now, v_integrity);

    RAISE NOTICE 'Seed selesai: 4 sales_person, 9 ref_asset_master, 7 debtor, 8 agrmnt. BusinessDt = %', v_business_dt;
END $$;

-- =====================================================================
-- Verifikasi cepat setelah seed (opsional, jalankan manual):
--
--   -- distribusi status agreement
--   SELECT contract_stat, count(*) FROM agrmnt GROUP BY 1 ORDER BY 1;
--   -- NEW:2 PAP:1 REJ:1 LIVE:3 RRD:1
--
--   -- klasifikasi halaman aktif vs collection (WHERE dari
--   -- querypagingpostgre.json: searchActiveAgreement/searchOverdueAgreement)
--   SELECT a.agrmnt_no,
--          CASE WHEN (SELECT MAX(business_dt) FROM business_dt)
--                    > (SELECT MIN(i.inst_due_dt) FROM inst_schdl i
--                        WHERE i.agrmnt_id = a.agrmnt_id AND i.inst_paid_amt < i.inst_amt)
--                      + a.grace_period THEN 'COLLECTION' ELSE 'ACTIVE' END AS halaman
--   FROM agrmnt a WHERE a.contract_stat = 'LIVE' ORDER BY a.agrmnt_no;
--   -- AGR2026081800006 & AGR2026061800007 -> COLLECTION, AGR2026091800005 -> ACTIVE
-- =====================================================================
