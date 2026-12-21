import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UcTemplateModule } from '@adins/uctemplate';
import { AgreementRoutingModule } from './agreement-routing.module';
import { AgrmntPagingComponent } from './agrmnt-paging/agrmnt-paging.component';
import { AgrmntAddFormComponent } from './agrmnt-add-form/agrmnt-add-form.component';
import { AgrmntViewComponent } from './agrmnt-view/agrmnt-view.component';
import { AgrmntApprovalPagingComponent } from './agrmnt-approval-paging/agrmnt-approval-paging.component';
import { AgrmntApprovalDetailComponent } from './agrmnt-approval-detail/agrmnt-approval-detail.component';
import { AgrmntApprovalViewComponent } from './agrmnt-approval-view/agrmnt-approval-view.component';
import { AgrmntMgmtPagingComponent } from './agrmnt-mgmt-paging/agrmnt-mgmt-paging.component';
import { PaymentInputComponent } from './payment-input/payment-input.component';
import { ColPagingComponent } from './col-paging/col-paging.component';
import { ColInputComponent } from './col-input/col-input.component';

@NgModule({
  declarations: [
    AgrmntPagingComponent, 
    AgrmntAddFormComponent, 
    AgrmntViewComponent, 
    AgrmntApprovalPagingComponent, 
    AgrmntApprovalDetailComponent, 
    AgrmntApprovalViewComponent,
    AgrmntMgmtPagingComponent, 
    PaymentInputComponent, 
    ColPagingComponent, 
    ColInputComponent],
    
  imports: [
    CommonModule,
    AgreementRoutingModule,
    UcTemplateModule
  ]
})
export class AgreementModule { }
