import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agrmnt-add-form',
  templateUrl: './agrmnt-add-form.component.html',
  styleUrls: ['./agrmnt-add-form.component.css']
})
export class AgrmntAddFormComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Agreement-add-form-ammar"
  }

  ngOnInit(): void {
  }

}
