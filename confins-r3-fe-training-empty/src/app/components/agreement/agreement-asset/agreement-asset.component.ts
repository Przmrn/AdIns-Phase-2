import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-agreement-asset',
  templateUrl: './agreement-asset.component.html',
  styleUrls: ['./agreement-asset.component.css']
})
export class AgreementAssetComponent implements OnInit {

  pageName: string = "";

  constructor() {
    this.pageName = "Agrmnt_asset_step2";
  }

  ngOnInit(): void {
  }

}

