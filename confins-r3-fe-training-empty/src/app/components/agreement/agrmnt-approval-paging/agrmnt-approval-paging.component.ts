import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agrmnt-approval-paging',
  templateUrl: './agrmnt-approval-paging.component.html',
  styleUrls: ['./agrmnt-approval-paging.component.css']
})
export class AgrmntApprovalPagingComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Agrmnt-approval-paging-ammar"
  }

  ngOnInit(): void {
  }

}
