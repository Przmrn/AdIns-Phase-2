import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-collection-paging',
  templateUrl: './collection-paging.component.html',
  styleUrls: ['./collection-paging.component.css']
})
export class CollectionPagingComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Col-paging";
  }

  ngOnInit(): void {
  }

}

