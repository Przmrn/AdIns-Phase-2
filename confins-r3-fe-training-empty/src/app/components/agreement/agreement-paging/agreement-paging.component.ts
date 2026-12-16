import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agreement-paging',
  templateUrl: './agreement-paging.component.html',
  styleUrls: ['./agreement-paging.component.css']
})
export class AgreementPagingComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Agrmnt-paging";
  }

  ngOnInit(): void {
  }

}

