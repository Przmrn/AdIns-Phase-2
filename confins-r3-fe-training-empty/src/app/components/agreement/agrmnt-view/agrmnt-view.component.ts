import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agrmnt-view',
  templateUrl: './agrmnt-view.component.html',
  styleUrls: ['./agrmnt-view.component.css']
})
export class AgrmntViewComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Agreement-view-ammar"
  }

  ngOnInit(): void {
  }

}
