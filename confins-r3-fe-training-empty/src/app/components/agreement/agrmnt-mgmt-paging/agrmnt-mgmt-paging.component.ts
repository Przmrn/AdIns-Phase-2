import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agrmnt-mgmt-paging',
  templateUrl: './agrmnt-mgmt-paging.component.html',
  styleUrls: ['./agrmnt-mgmt-paging.component.css']
})
export class AgrmntMgmtPagingComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Agreement-mngmnt-paging-ammar"
  }

  ngOnInit(): void {
  }

}
