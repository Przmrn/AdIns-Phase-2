import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agreement-view',
  templateUrl: './agreement-view.component.html',
  styleUrls: ['./agreement-view.component.css']
})
export class AgreementViewComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Agrmnt_view";
  }

  ngOnInit(): void {
  }

}

