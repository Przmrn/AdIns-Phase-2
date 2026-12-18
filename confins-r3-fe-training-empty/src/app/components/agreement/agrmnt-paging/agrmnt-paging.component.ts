import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agrmnt-paging',
  templateUrl: './agrmnt-paging.component.html',
  styleUrls: ['./agrmnt-paging.component.css']
})
export class AgrmntPagingComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Agreement-paging-ammar"
  }

  ngOnInit(): void {
  }

}
