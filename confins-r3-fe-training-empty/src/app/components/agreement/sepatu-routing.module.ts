import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PathConstant } from '../../shared/PathConstant';
import { AgreementPagingComponent } from './agreement-paging/agreement-paging.component';
import { AgreementAddComponent } from './agreement-add/agreement-add.component';
import { AgreementViewComponent } from './agreement-view/agreement-view.component';
import { AgreementDebtorComponent } from './agreement-debtor/agreement-debtor.component';
import { AgreementAssetComponent } from './agreement-asset/agreement-asset.component';
import { AgreementFinancialComponent } from './agreement-financial/agreement-financial.component';
import { AgreementApprovalComponent } from './agreement-approval/agreement-approval.component';

const routes: Routes = [
    {
        path: PathConstant.AGREEMENT_PAGING,
        component: AgreementPagingComponent,
        data: { title: 'sepatu Paging' }
    },    
    {
        path: PathConstant.AGREEMENT_VIEW,
        component: AgreementViewComponent,
        data: { title: 'sepatu View' }
    },
    {
        path: PathConstant.AGREEMENT_ADD,
        component: AgreementAddComponent,
        data: { title: 'sepatu edit' }
    }
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
})
export class SepatuRoutingModule { }