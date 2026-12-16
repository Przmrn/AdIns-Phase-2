import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-sepatu-paging',
  templateUrl: './sepatu-paging.component.html',
  styleUrls: ['./sepatu-paging.component.css']
})
export class SepatuPagingComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "SepatuPaging";
  }

  ngOnInit(): void {
  }

}
