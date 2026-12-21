import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agrmnt-approval-view',
  templateUrl: './agrmnt-approval-view.component.html',
  styleUrls: ['./agrmnt-approval-view.component.css']
})
export class AgrmntApprovalViewComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Agreement-approvalview-ammar"
  }

  ngOnInit(): void {
  }

}
