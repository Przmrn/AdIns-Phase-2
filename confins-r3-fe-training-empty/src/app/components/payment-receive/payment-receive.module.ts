import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UcTemplateModule } from '@adins/uctemplate';
import { AgreementManagementPagingComponent } from './agreement-management-paging/agreement-management-paging.component';
import { PaymentReceiveDetailComponent } from './payment-receive-detail/payment-receive-detail.component';

@NgModule({
    declarations: [
        AgreementManagementPagingComponent,
        PaymentReceiveDetailComponent
    ],
    imports: [
        CommonModule,
        UcTemplateModule
        // Add this feature's routing module here after creating it.
    ]
})
export class PaymentReceiveModule { }

