import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UcTemplateModule } from '@adins/uctemplate';
import { AgreementPagingComponent } from './agreement-paging/agreement-paging.component';
import { AgreementAddComponent } from './agreement-add/agreement-add.component';
import { AgreementViewComponent } from './agreement-view/agreement-view.component';
import { AgreementDebtorComponent } from './agreement-debtor/agreement-debtor.component';
import { AgreementAssetComponent } from './agreement-asset/agreement-asset.component';
import { AgreementFinancialComponent } from './agreement-financial/agreement-financial.component';
import { AgreementApprovalComponent } from './agreement-approval/agreement-approval.component';

@NgModule({
    declarations: [
        AgreementPagingComponent,
        AgreementAddComponent,
        AgreementViewComponent,
        AgreementDebtorComponent,
        AgreementAssetComponent,
        AgreementFinancialComponent,
        AgreementApprovalComponent
    ],
    imports: [
        CommonModule,
        UcTemplateModule
        // Add this feature's routing module here after creating it.
    ]
})
export class AgreementModule { }

