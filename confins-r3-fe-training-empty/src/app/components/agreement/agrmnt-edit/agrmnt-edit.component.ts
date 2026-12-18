import { UcTemplateService } from '@adins/uctemplate';
import { HttpClient } from '@angular/common/http';
import { Component, EventEmitter, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { URLConstant } from 'app/shared/constant/URLConstant';

@Component({
  selector: 'app-agrmnt-edit',
  templateUrl: './agrmnt-edit.component.html',
  styleUrls: ['./agrmnt-edit.component.css']
})
export class AgrmntEditComponent implements OnInit {
  pageName: string = "";
  readonly STEP3_PAGE: string = "Agreement-financial-step3-ammar";
  readonly STEP3_TABLE_ID: string = "529f793f-1948-4256-aefe-4ea4d80c1a76";
  enjiForm!: NgForm;
  dicts!: Record<string, any>;
  notifyUpdateTable: EventEmitter<any> = new EventEmitter<any>();

  constructor(private http: HttpClient, private uctemplateSvc: UcTemplateService, private route: ActivatedRoute) {
    this.pageName = "Agreement-detail-ammar"
  }

  ngOnInit(): void {
  }

  handler = {
    callback: ($event) => this.callback($event)
  };

  onUpdateDicts(event: any) {
    this.dicts = event;
  }

  callback(ev) {
    if (ev == 'HitungNtf') {
      this.hitungNtf();
    } else if (ev == 'SimulasiAngsuran') {
      this.simulasiAngsuran();
    } else if (ev == 'Tenor' || ev == 'InterestRate') {
      this.enjiForm = this.uctemplateSvc.container.getEnjiForm();
      this.resetSimulasi();
    }
  }

  hitungNtf() {
    this.enjiForm = this.uctemplateSvc.container.getEnjiForm();
    const otrAmt = Number(this.getValue("OtrAmt")) || 0;
    const downpaymentAmt = Number(this.getValue("DownpaymentAmt")) || 0;

    this.enjiForm?.form?.get("NtfAmt")?.setValue(otrAmt - downpaymentAmt);
    this.resetSimulasi();
  }

  simulasiAngsuran() {
    this.enjiForm = this.uctemplateSvc.container.getEnjiForm();
    const apiUrl = URLConstant.env.LocalHostBE + 'v1/Agrmnt/SimulasiAngsuran';
    const reqObj = {
      AgrmntId: this.getAgrmntId(),
      DownpaymentAmt: this.getValue("DownpaymentAmt"),
      Tenor: this.getValue("Tenor"),
      InterestRate: this.getValue("InterestRate")
    };

    this.http.post(apiUrl, reqObj).subscribe({
      next: (response: any) => {
        this.enjiForm?.form?.get("NtfAmt")?.setValue(response.NtfAmt);
        this.enjiForm?.form?.get("InstAmt")?.setValue(response.InstAmt);
        this.updateTable(response.ListInstSchdl ?? []);
      },
      error: () => {
        this.resetSimulasi();
      }
    });
  }

  private getValue(variable: string): any {
    const formValue = this.enjiForm?.form?.get(variable)?.value;
    if (formValue !== undefined && formValue !== null && formValue !== "") {
      return formValue;
    }
    return this.dicts?.[this.STEP3_PAGE]?.formRaw?.[variable]
      ?? this.dicts?.formRaw?.[variable];
  }

  private getAgrmntId(): number {
    return Number(this.dicts?.AgrmntId ?? this.route.snapshot.queryParamMap.get("AgrmntId"));
  }

  private resetSimulasi() {
    this.enjiForm?.form?.get("InstAmt")?.setValue(0);
    this.updateTable([]);
  }

  private updateTable(list: any[]) {
    const item = this.uctemplateSvc.listMapComponent?.[this.STEP3_PAGE]?.get(this.STEP3_TABLE_ID);
    if (!item) {
      return;
    }
    item.component.resultData = { Data: list };
    item.component.totalData = list.length;
    this.notifyUpdateTable.emit({ id: item.component.id, component: item.component });
  }

}
