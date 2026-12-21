import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PathConstant } from '../../shared/PathConstant';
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

const routes: Routes = [
  {
    path: PathConstant.AGRMNT_PAGING,
    component: AgrmntPagingComponent,
    data: { title: 'Agreement Paging' }
  },
  {
    path: PathConstant.AGRMNT_ADD_FORM,
    component: AgrmntAddFormComponent,
    data: { title: 'Add Agreement' }
  },
  {
    path: PathConstant.AGRMNT_VIEW,
    component: AgrmntViewComponent,
    data: { title: 'Agreement View' }
  },
  // {
  //   path: PathConstant.AGRMNT_EDIT,
  //   component: AgrmntApprovalDetailComponent,
  //   data: { title: 'Credit Application Detail' }
  // },
  {
    path: PathConstant.AGRMNT_APPROVAL_PAGING,
    component: AgrmntApprovalPagingComponent,
    data: { title: 'Agreement Approval' }
  },
  {
    path: PathConstant.AGRMNT_APPROVAL_DETAIL,
    component: AgrmntApprovalDetailComponent,
    data: { title: 'Credit Approval Detail' }
  },
  {
    path: PathConstant.AGRMNT_APPROVAL_VIEW,
    component: AgrmntApprovalViewComponent,
    data: { title: 'Credit Approval View' }
  },
  {
    path: PathConstant.AGRMNT_MGMT_PAGING,
    component: AgrmntMgmtPagingComponent,
    data: { title: 'Agreement Management' }
  },
  {
    path: PathConstant.PAYMENT_INPUT,
    component: PaymentInputComponent,
    data: { title: 'Payment Receive Detail' }
  },
  {
    path: PathConstant.COL_PAGING,
    component: ColPagingComponent,
    data: { title: 'Collection Management' }
  },
  {
    path: PathConstant.COL_INPUT,
    component: ColInputComponent,
    data: { title: 'Collection Activity' }
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AgreementRoutingModule { }
