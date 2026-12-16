import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agreement-financial',
  templateUrl: './agreement-financial.component.html',
  styleUrls: ['./agreement-financial.component.css']
})
export class AgreementFinancialComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Agrmnt_detail_step3";
  }

  ngOnInit(): void {
  }

}

