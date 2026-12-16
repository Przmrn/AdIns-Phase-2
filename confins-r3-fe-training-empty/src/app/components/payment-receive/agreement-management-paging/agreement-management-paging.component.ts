import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agreement-management-paging',
  templateUrl: './agreement-management-paging.component.html',
  styleUrls: ['./agreement-management-paging.component.css']
})
export class AgreementManagementPagingComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "AgrmntMgmt-paging";
  }

  ngOnInit(): void {
  }

}

