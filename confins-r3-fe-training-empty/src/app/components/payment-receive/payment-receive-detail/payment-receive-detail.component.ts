import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-payment-receive-detail',
  templateUrl: './payment-receive-detail.component.html',
  styleUrls: ['./payment-receive-detail.component.css']
})
export class PaymentReceiveDetailComponent implements OnInit {

  pageName: string = "";

  constructor() {
    // Temporary page name: match this with the page published in Form Builder.
    this.pageName = "Payment_input_detail";
  }

  ngOnInit(): void {
  }

}

