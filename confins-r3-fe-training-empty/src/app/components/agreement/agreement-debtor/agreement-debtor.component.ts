import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agreement-debtor',
  templateUrl: './agreement-debtor.component.html',
  styleUrls: ['./agreement-debtor.component.css']
})
export class AgreementDebtorComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Agrmnt_debtor_step1";
  }

  ngOnInit(): void {
  }

}

