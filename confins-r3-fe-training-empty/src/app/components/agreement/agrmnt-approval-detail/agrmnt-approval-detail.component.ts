import { Component, EventEmitter } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { NgForm } from '@angular/forms';
import { UcTemplateService } from '@adins/uctemplate';
import { URLConstant } from 'app/shared/constant/URLConstant';

@Component({
  selector: 'app-agrmnt-approval-detail',
  templateUrl: './agrmnt-approval-detail.component.html',
  styleUrls: ['./agrmnt-approval-detail.component.css']
})
export class AgrmntApprovalDetailComponent {
  pageName: string;
  financialPageName: string;
  simulationTableId: string;

  enjiForm!: NgForm;
  errorMessage: string = '';
  notifyUpdateTable = new EventEmitter<any>();

  constructor(
    private http: HttpClient,
    private ucTemplateService: UcTemplateService,
    private route: ActivatedRoute
  ) {
    this.pageName = 'Agreement-detail-ammar';
    this.financialPageName = 'Agreement-financial-step3-ammar';
    this.simulationTableId = '529f793f-1948-4256-aefe-4ea4d80c1a76';
  }

  handler = {
    callback: (event: any) => this.callback(event)
  };

  callback(event: any) {const key = typeof event === 'string'
      ? event
      : event.Key || event.key;

    this.enjiForm = this.ucTemplateService.container.getEnjiForm();

    if (key === 'SimulasiAngsuran') {this.simulasiAngsuran();
    } else if (
      key === 'DownPaymentAmt' ||
      key === 'Tenor' ||
      key === 'InterestRate'
    ) {
      this.resetSimulasi();
    }
  }

  resetSimulasi() {
    const form = this.enjiForm.form;
    const data = form.getRawValue();
    form.get('NtfAmt')?.setValue(Number(data.OtrAmt) - Number(data.DownPaymentAmt)
    );

    form.get('InstAmt')?.setValue(0);
    this.errorMessage = '';
    this.updateTable([]);
  }

  simulasiAngsuran() {this.resetSimulasi();
    const data = this.enjiForm.form.getRawValue();
    const request = {
      AgrmntId: Number(this.route.snapshot.queryParamMap.get('AgrmntId')),
      DownpaymentAmt: data.DownPaymentAmt,
      Tenor: Number(data.Tenor),
      InterestRate: data.InterestRate
    };

    const url = URLConstant.env.LocalHostBE.replace(/\/$/, '')
      + '/v1/Agrmnt/SimulasiAngsuran';

    this.http.post(url, request).subscribe({
      next: (response: any) => {const result = response.ReturnObject ?? response;
        if (!Array.isArray(result.ListInstSchdl)) {this.errorMessage = 'Simulasi angsuran gagal.';
          return;
        }

        this.enjiForm.form.get('NtfAmt')?.setValue(result.NtfAmt);
        this.enjiForm.form.get('InstAmt')?.setValue(result.InstAmt);

        const rows = result.ListInstSchdl.map(item => ({
          ...item,
          OSPrincipalAmount: item.OsPrincipalAmount,
          OSInterestAmount: item.OsInterestAmount
        }));
        this.updateTable(rows);
      },
      error: (error: any) => {
        this.errorMessage = error.error?.Message
          || 'Simulasi angsuran gagal.';
      }
    });
  }

  updateTable(data: any[]) {
    const page = this.ucTemplateService.listMapComponent[
      this.financialPageName
    ];
    const table = page?.get(this.simulationTableId);
    if (!table) {
      return;
    }
    table.component.resultData = { Data: data };
    table.component.totalData = data.length;

    this.notifyUpdateTable.emit({
      id: table.component.id,
      component: table.component
    });
  }
}