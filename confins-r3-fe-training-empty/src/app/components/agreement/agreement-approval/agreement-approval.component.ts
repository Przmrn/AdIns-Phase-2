import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agreement-approval',
  templateUrl: './agreement-approval.component.html',
  styleUrls: ['./agreement-approval.component.css']
})
export class AgreementApprovalComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Agrmnt-approval-paging";
  }

  ngOnInit(): void {
  }

}

