import { Component, OnInit } from '@angular/core';
import { UcTemplateModule } from '@adins/uctemplate';

@Component({
  selector: 'app-sepatu-edit',
  templateUrl: './sepatu-edit.component.html',
  styleUrls: ['./sepatu-edit.component.css']
})
export class SepatuEditComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "sepatu-edit-ammar";
  }

  ngOnInit(): void {
  }

}
