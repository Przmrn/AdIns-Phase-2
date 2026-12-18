-- =====================================================================
-- SEEDER DATA DUMMY - TEMPLATE CONTEXT (POSTGRESQL)
-- Mengikuti skema hasil migrasi 20261218104417_InitialMigrate
-- Akun audit : admin / admin
-- Business date : 2026-12-18
-- =====================================================================

DO $$
DECLARE
    iVal      VARCHAR(500) := '100';
    user_crt  VARCHAR(50)  := 'admin';
    user_upd  VARCHAR(50)  := 'admin';
    dtm_crt   TIMESTAMP    := NOW();
    dtm_upd   TIMESTAMP    := NOW();

    -- SALES PERSON
    sp1_id BIGINT;
    sp2_id BIGINT;
    sp3_id BIGINT;

    -- REF ASSET MASTER
    asset1_id BIGINT;
    asset2_id BIGINT;
    asset3_id BIGINT;
    asset4_id BIGINT;
    asset5_id BIGINT;
    asset6_id BIGINT;
    asset7_id BIGINT;

    -- DEBTOR
    debtor1_id BIGINT;
    debtor2_id BIGINT;
    debtor3_id BIGINT;
    debtor4_id BIGINT;
    debtor5_id BIGINT;

    -- AGRMNT
    agrmnt1_id BIGINT;
    agrmnt2_id BIGINT;
    agrmnt3_id BIGINT;
    agrmnt4_id BIGINT;
    agrmnt5_id BIGINT;
    agrmnt6_id BIGINT;

    -- PAY HIST H
    payhist1_id BIGINT;
    payhist2_id BIGINT;
    payhist3_id BIGINT;
    payhist4_id BIGINT;
BEGIN
    -- Bersihkan tabel & reset identity sequence
    TRUNCATE TABLE
        col_activity,
        pay_hist_d,
        pay_hist_h,
        inst_schdl,
        agrmnt_asset,
        agrmnt,
        debtor,
        ref_asset_master,
        sales_person,
        master_sequence,
        general_settings,
        business_dt
    RESTART IDENTITY CASCADE;

    -- ================================================================
    -- 1. BUSINESS_DT
    -- ================================================================
    INSERT INTO business_dt (business_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('2026-12-18', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- ================================================================
    -- 2. GENERAL_SETTINGS
    --    lc_rate = 0.001 (0.1% per hari keterlambatan)
    -- ================================================================
    INSERT INTO general_settings (lc_rate, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('0.001', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- ================================================================
    -- 3. MASTER_SEQUENCE
    --    seq_no = nomor terakhir yang sudah dipakai
    -- ================================================================
    INSERT INTO master_sequence (master_seq_code, seq_no, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES
        ('DEBTOR_NO', 5, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        ('AGRMNT_NO', 6, user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- ================================================================
    -- 4. SALES_PERSON
    -- ================================================================
    INSERT INTO sales_person (sales_person_name, sales_nik, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Andi Wijaya', 'NIK0000001', user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING sales_person_id INTO sp1_id;

    INSERT INTO sales_person (sales_person_name, sales_nik, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Siti Rahmawati', 'NIK0000002', user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING sales_person_id INTO sp2_id;

    INSERT INTO sales_person (sales_person_name, sales_nik, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Rudi Hartono', 'NIK0000003', user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING sales_person_id INTO sp3_id;

    -- ================================================================
    -- 5. REF_ASSET_MASTER
    -- ================================================================
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Honda Beat 110cc', 'MOTOR', 18000000.00, TRUE, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING ref_asset_master_id INTO asset1_id;

    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Yamaha NMAX 155cc', 'MOTOR', 32000000.00, TRUE, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING ref_asset_master_id INTO asset2_id;

    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Toyota Avanza 1.3 G', 'MOBIL', 235000000.00, TRUE, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING ref_asset_master_id INTO asset3_id;

    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Honda Brio Satya E', 'MOBIL', 170000000.00, TRUE, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING ref_asset_master_id INTO asset4_id;

    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Asus VivoBook 14', 'ELEKTRONIK', 9500000.00, TRUE, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING ref_asset_master_id INTO asset5_id;

    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('LG Kulkas 2 Pintu', 'ELEKTRONIK', 4200000.00, TRUE, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING ref_asset_master_id INTO asset6_id;

    -- Asset non aktif (untuk uji validasi asset master non aktif)
    INSERT INTO ref_asset_master (asset_name, asset_category, asset_price, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('Sharp Mesin Cuci 8kg', 'ELEKTRONIK', 3000000.00, FALSE, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING ref_asset_master_id INTO asset7_id;

    -- ================================================================
    -- 6. DEBTOR
    -- ================================================================
    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00001', 'Budi Santoso', '3171012505900001', 'Jl. Sudirman No. 10', 'Jakarta Pusat', '10110', 12000000.00, '081234567890', 'budi.santoso@mail.com', 1, 2, 'Karet Tengsin', 'Tanah Abang', '1990-05-25', 'M', 'Karyawan Swasta', user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING debtor_id INTO debtor1_id;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00002', 'Siti Aminah', '3578014202880002', 'Jl. Ahmad Yani No. 25', 'Surabaya', '60231', 15000000.00, '081298765432', 'siti.aminah@mail.com', 3, 4, 'Wonokromo', 'Wonokromo', '1988-02-02', 'F', 'Wiraswasta', user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING debtor_id INTO debtor2_id;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00003', 'Michael Chandra', '3273011507930003', 'Jl. Pasteur No. 15', 'Bandung', '40161', 10000000.00, '085712345678', 'michael.chandra@mail.com', 5, 6, 'Pasteur', 'Sukajadi', '1993-07-15', 'M', 'Pegawai Negeri', user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING debtor_id INTO debtor3_id;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00004', 'Sarah Lestari', '1271016604950004', 'Jl. Gatot Subroto No. 5', 'Medan', '20112', 8500000.00, '082165432109', 'sarah.lestari@mail.com', 2, 3, 'Petisah', 'Medan Petisah', '1995-04-26', 'F', 'Guru', user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING debtor_id INTO debtor4_id;

    INSERT INTO debtor (debtor_no, full_name, id_no, address, city, zip_code, income, phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt, gender, occupation, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES ('CUST00005', 'David Kurniawan', '3471010512850005', 'Jl. Malioboro No. 50', 'Yogyakarta', '55213', 20000000.00, '081390123456', 'david.kurniawan@mail.com', 7, 8, 'Sosromenduran', 'Gedongtengen', '1985-12-05', 'M', 'Dokter', user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING debtor_id INTO debtor5_id;

    -- ================================================================
    -- 7. AGRMNT
    --    Skenario status:
    --    1) NEW  : belum ada debtor, barang sudah dipilih
    --    2) PAP  : sudah simulasi & lengkapi data, menunggu approval
    --    3) LIVE : cicilan ke-1 sudah bayar (termasuk LC), cicilan ke-2 overdue
    --    4) LIVE : belum bayar sama sekali, cicilan ke-1 overdue
    --    5) RRD  : lunas (semua cicilan sudah dibayar)
    --    6) REJ  : ditolak saat credit approval
    -- ================================================================

    -- Agrmnt 1 : NEW (debtor masih NULL)
    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (NULL, sp1_id, 'AGR2026120100001', NULL, NULL, NULL, NULL, NULL, '2026-12-01', 'NEW', 18000000.00, 0.00, 0.00, 0, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING agrmnt_id INTO agrmnt1_id;

    -- Agrmnt 2 : PAP (OTR 18.000.000, DP 3.000.000, NTF 15.000.000, tenor 12, bunga 12%)
    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (debtor1_id, sp1_id, 'AGR2026120200002', 15000000.00, 3000000.00, 12, 12.000000, 1400000.00, '2026-12-02', 'PAP', 18000000.00, 15000000.00, 1800000.00, 0, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING agrmnt_id INTO agrmnt2_id;

    -- Agrmnt 3 : LIVE (OTR 235.000.000, DP 47.000.000, NTF 188.000.000, tenor 12, bunga 10%)
    -- Os principal : 188.000.000 - 15.666.666,67 = 172.333.333,33
    -- Os interest  : 18.800.000 - 1.566.666,67 = 17.233.333,33
    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (debtor2_id, sp2_id, 'AGR2026101500003', 188000000.00, 47000000.00, 12, 10.000000, 17233333.33, '2026-10-15', 'LIVE', 235000000.00, 172333333.33, 17233333.33, 0, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING agrmnt_id INTO agrmnt3_id;

    -- Agrmnt 4 : LIVE (OTR 9.500.000, DP 1.500.000, NTF 8.000.000, tenor 6, bunga 12%)
    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (debtor3_id, sp2_id, 'AGR2026110500004', 8000000.00, 1500000.00, 6, 12.000000, 1413333.33, '2026-11-05', 'LIVE', 9500000.00, 8000000.00, 480000.00, 0, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING agrmnt_id INTO agrmnt4_id;

    -- Agrmnt 5 : RRD / LUNAS (OTR 4.200.000, DP 700.000, NTF 3.500.000, tenor 3, bunga 0%)
    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (debtor4_id, sp3_id, 'AGR2026091000005', 3500000.00, 700000.00, 3, 0.000000, 1166666.67, '2026-09-10', 'RRD', 4200000.00, 0.00, 0.00, 0, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING agrmnt_id INTO agrmnt5_id;

    -- Agrmnt 6 : REJ (OTR 32.000.000, DP 6.400.000, NTF 25.600.000, tenor 12, bunga 11%)
    INSERT INTO agrmnt (debtor_id, sales_person_id, agrmnt_no, ntf_amt, downpayment_amt, tenor, interest_rate, inst_amt, agrmnt_dt, contract_stat, otr_amt, os_principal_amt, os_interest_amt, grace_period, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (debtor5_id, sp3_id, 'AGR2026081500006', 25600000.00, 6400000.00, 12, 11.000000, 2368000.00, '2026-08-15', 'REJ', 32000000.00, 25600000.00, 2816000.00, 0, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING agrmnt_id INTO agrmnt6_id;

    -- ================================================================
    -- 8. AGRMNT_ASSET
    -- ================================================================
    INSERT INTO agrmnt_asset (agrmnt_id, ref_asset_master_id, asset_detail_info, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES
        (agrmnt1_id, asset1_id, 'Honda Beat 110cc warna hitam, tahun 2026', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt2_id, asset1_id, 'Honda Beat 110cc warna putih, tahun 2026', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, asset3_id, 'Toyota Avanza 1.3 G AT, tahun 2025', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt4_id, asset5_id, 'Asus VivoBook 14 Core i5, RAM 16GB', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt5_id, asset6_id, 'LG Kulkas 2 Pintu 300L, tahun 2026', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt6_id, asset2_id, 'Yamaha NMAX 155cc warna abu-abu, tahun 2026', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- ================================================================
    -- 9. INST_SCHDL
    --    Hanya untuk status LIVE & RRD
    -- ================================================================

    -- Agrmnt 3 : 12 cicilan, cicilan ke-1 sudah dibayar + LC, sisanya belum
    INSERT INTO inst_schdl (agrmnt_id, inst_seq_no, principal_amt, interest_amt, inst_amt, inst_paid_amt, lc_amt, inst_due_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES
        (agrmnt3_id, 1,  15666666.67, 1566666.67, 17233333.33, 17233333.33, 86166.67, '2026-11-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 2,  15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2026-12-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 3,  15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-01-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 4,  15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-02-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 5,  15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-03-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 6,  15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-04-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 7,  15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-05-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 8,  15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-06-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 9,  15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-07-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 10, 15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-08-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 11, 15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-09-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, 12, 15666666.67, 1566666.67, 17233333.33, 0.00, 0.00, '2027-10-15', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- Agrmnt 4 : 6 cicilan, belum ada yang dibayar (overdue mulai 2026-12-05)
    INSERT INTO inst_schdl (agrmnt_id, inst_seq_no, principal_amt, interest_amt, inst_amt, inst_paid_amt, lc_amt, inst_due_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES
        (agrmnt4_id, 1, 1333333.33, 80000.00, 1413333.33, 0.00, 0.00, '2026-12-05', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt4_id, 2, 1333333.33, 80000.00, 1413333.33, 0.00, 0.00, '2027-01-05', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt4_id, 3, 1333333.33, 80000.00, 1413333.33, 0.00, 0.00, '2027-02-05', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt4_id, 4, 1333333.33, 80000.00, 1413333.33, 0.00, 0.00, '2027-03-05', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt4_id, 5, 1333333.33, 80000.00, 1413333.33, 0.00, 0.00, '2027-04-05', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt4_id, 6, 1333333.33, 80000.00, 1413333.33, 0.00, 0.00, '2027-05-05', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- Agrmnt 5 : 3 cicilan, semua sudah dibayar (lunas)
    INSERT INTO inst_schdl (agrmnt_id, inst_seq_no, principal_amt, interest_amt, inst_amt, inst_paid_amt, lc_amt, inst_due_dt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES
        (agrmnt5_id, 1, 1166666.67, 0.00, 1166666.67, 1166666.67, 0.00, '2026-10-10', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt5_id, 2, 1166666.67, 0.00, 1166666.67, 1166666.67, 0.00, '2026-11-10', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt5_id, 3, 1166666.67, 0.00, 1166666.67, 1166666.67, 0.00, '2026-12-10', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- ================================================================
    -- 10. PAY_HIST_H
    -- ================================================================
    -- Agrmnt 3 cicilan 1 (telat 5 hari: 5 x 0.001 x 17.233.333,33 = 86.166,67)
    INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (agrmnt3_id, '2026-11-20', '2026-11-20', 17319500.00, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING pay_hist_h_id INTO payhist1_id;

    -- Agrmnt 5 cicilan 1, 2, 3
    INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (agrmnt5_id, '2026-10-08', '2026-10-08', 1166666.67, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING pay_hist_h_id INTO payhist2_id;

    INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (agrmnt5_id, '2026-11-09', '2026-11-09', 1166666.67, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING pay_hist_h_id INTO payhist3_id;

    INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES (agrmnt5_id, '2026-12-08', '2026-12-08', 1166666.67, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING pay_hist_h_id INTO payhist4_id;

    -- ================================================================
    -- 11. PAY_HIST_D
    --     PaymentAllocation: INST_AMT / LC
    -- ================================================================
    INSERT INTO pay_hist_d (pay_hist_h_id, inst_seq_no, payment_allocation, amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES
        (payhist1_id, 1, 'INST_AMT', 17233333.33, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (payhist1_id, 1, 'LC', 86166.67, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (payhist2_id, 1, 'INST_AMT', 1166666.67, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (payhist3_id, 2, 'INST_AMT', 1166666.67, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (payhist4_id, 3, 'INST_AMT', 1166666.67, user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- ================================================================
    -- 12. COL_ACTIVITY
    --     ActivityResult: Success / Failed
    -- ================================================================
    INSERT INTO col_activity (agrmnt_id, activity_dt, activity_result, notes, lc_amt, total_paid_amt, inst_paid_amt, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value)
    VALUES
        (agrmnt3_id, '2026-11-18 10:00:00', 'Failed', 'Debitur minta perpanjangan pembayaran 2 hari', NULL, NULL, NULL, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt3_id, '2026-11-20 11:15:00', 'Success', 'Pembayaran cicilan ke-1 termasuk denda keterlambatan', 86166.67, 17319500.00, 17233333.33, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
        (agrmnt4_id, '2026-12-10 09:30:00', 'Failed', 'Debitur belum membayar, dijadwalkan follow up minggu depan', NULL, NULL, NULL, user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    RAISE NOTICE 'Seeder data dummy berhasil dijalankan.';
END $$;
