import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-payment-input',
  templateUrl: './payment-input.component.html',
  styleUrls: ['./payment-input.component.css']
})
export class PaymentInputComponent implements OnInit {
  pageName: string = "";

  constructor() {
    this.pageName = "Payments-detail-ammar"
  }

  ngOnInit(): void {
  }

}
