BEGIN;

DO $$
DECLARE
	v_debtor_id BIGINT;
	v_sales_person_id BIGINT;
	v_asset_id BIGINT;
	v_agreement_id BIGINT;
	v_pay_hist_h_id BIGINT;
BEGIN
	INSERT INTO debtor (
		debtor_no, full_name, id_no, address, city, zip_code, income,
		phone_number, email, rt, rw, kelurahan, kecamatan, birth_dt,
		gender, occupation
	) VALUES (
		'SEED-D-001', 'Budi Santoso', 'TEST000000000001',
		'Jl. Contoh No. 10', 'Jakarta', '10110', 12000000,
		'081200000001', 'budi.seed@example.test', 1, 2,
		'Gambir', 'Gambir', DATE '1990-05-15', 'M', 'Karyawan'
	) RETURNING debtor_id INTO v_debtor_id;

	INSERT INTO sales_person_rows (sales_person_name, sales_nik)
	VALUES ('Sales Demo', 'TEST000001')
	RETURNING sales_person_id INTO v_sales_person_id;

	INSERT INTO ref_asset_master_rows (asset_name, asset_category, asset_price, is_active)
	VALUES ('Motor Demo 150cc', 'MOTORCYCLE', 18000000, TRUE)
	RETURNING ref_asset_master_id INTO v_asset_id;

	INSERT INTO agrmnt (
		debtor_id, sales_person_id, agreement_no, ntf_amt, down_payment_amt,
		tenor, interest_rate, installment_amt, agreement_dt, contract_stat,
		otr_amt, os_principal_amt, os_interest_amt, grace_period
	) VALUES (
		v_debtor_id, v_sales_person_id, 'AGR-SEED-001', 15000000, 3000000,
		12, 12.00, 1100000, DATE '2026-01-15', 'ACT',
		18000000, 12000000, 1200000, 0
	) RETURNING agreement_id INTO v_agreement_id;

	INSERT INTO agrmnt_asset (agreement_id, ref_asset_master_id, asset_detail_info)
	VALUES (v_agreement_id, v_asset_id, 'Warna hitam, unit demo');

	INSERT INTO inst_schdl (
		agrmnt_id, inst_seq_no, principal_amt, interest_amt, inst_amt,
		inst_paid_amt, lc_amt, inst_due_dt
	) VALUES
		(v_agreement_id, 1, 1000000, 100000, 1100000, 1100000, 0, DATE '2026-02-15'),
		(v_agreement_id, 2, 1000000, 100000, 1100000, 0, 0, DATE '2026-03-15');

	INSERT INTO pay_hist_h (agrmnt_id, post_dt, value_dt, total_paid_amt)
	VALUES (v_agreement_id, DATE '2026-02-15', DATE '2026-02-15', 1100000)
	RETURNING pay_hist_h_id INTO v_pay_hist_h_id;

	INSERT INTO pay_hist_d (pay_hist_h_id, inst_seq_no, payment_allocation, amt)
	VALUES (v_pay_hist_h_id, 1, 'INSTALLMENT', 1100000);

	INSERT INTO col_activity (
		agrmnt_id, activity_dt, activity_result, notes,
		lc_amt, total_paid_amt, inst_paid_amt
	) VALUES (
		v_agreement_id, DATE '2026-02-15', 'CONTACTED',
		'Pembayaran angsuran pertama diterima.', 0, 1100000, 1100000
	);

	INSERT INTO business_dt (business_dt)
	VALUES (DATE '2026-02-15');

	INSERT INTO master_sequence_rows (master_seq_code, seq_no)
	VALUES ('AGR', 2);

	INSERT INTO general_setting_rows (lc_rate)
	VALUES ('0.001');
END $$;

COMMIT;
