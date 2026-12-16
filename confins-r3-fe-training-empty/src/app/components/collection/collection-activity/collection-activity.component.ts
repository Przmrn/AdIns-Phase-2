import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-collection-activity',
  templateUrl: './collection-activity.component.html',
  styleUrls: ['./collection-activity.component.css']
})
export class CollectionActivityComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Col_input";
  }

  ngOnInit(): void {
  }

}

