import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agreement-add',
  templateUrl: './agreement-add.component.html',
  styleUrls: ['./agreement-add.component.css']
})
export class AgreementAddComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Agrmnt_add_form";
  }

  ngOnInit(): void {
  }

}

