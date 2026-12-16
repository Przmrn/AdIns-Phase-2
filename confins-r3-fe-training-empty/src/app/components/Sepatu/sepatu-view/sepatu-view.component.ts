import { Component, OnInit } from '@angular/core';
import { UcTemplateModule } from '@adins/uctemplate';

@Component({
  selector: 'app-sepatu-view',
  templateUrl: './sepatu-view.component.html',
  styleUrls: ['./sepatu-view.component.css']
})
export class SepatuViewComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Sepatu-view-ammar";
  }

  ngOnInit(): void {
  }

}
