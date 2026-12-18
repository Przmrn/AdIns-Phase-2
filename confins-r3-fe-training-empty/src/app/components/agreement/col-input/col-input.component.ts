import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-col-input',
  templateUrl: './col-input.component.html',
  styleUrls: ['./col-input.component.css']
})
export class ColInputComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Col_input-ammar"
  }

  ngOnInit(): void {
  }

}
