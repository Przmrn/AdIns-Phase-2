import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agrmnt-approval-detail',
  templateUrl: './agrmnt-approval-detail.component.html',
  styleUrls: ['./agrmnt-approval-detail.component.css']
})
export class AgrmntApprovalDetailComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Agreement-detail-ammar"
  }

  ngOnInit(): void {
  }

}
