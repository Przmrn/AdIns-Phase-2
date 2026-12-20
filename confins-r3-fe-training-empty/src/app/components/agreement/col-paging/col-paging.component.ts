import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-col-paging',
  templateUrl: './col-paging.component.html',
  styleUrls: ['./col-paging.component.css']
})
export class ColPagingComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Coll-paging-ammar"
  }

  ngOnInit(): void {
  }

}
