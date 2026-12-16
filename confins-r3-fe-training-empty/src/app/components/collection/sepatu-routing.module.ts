import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PathConstant } from '../../shared/PathConstant';
import { SepatuPagingComponent } from './sepatu-paging/sepatu-paging.component';
import { SepatuViewComponent } from './sepatu-view/sepatu-view.component';
import { SepatuEditComponent } from './sepatu-edit/sepatu-edit.component';

const routes: Routes = [
    {
        path: PathConstant.SEPATU_PAGING,
        component: SepatuPagingComponent,
        data: { title: 'sepatu Paging' }
    },    
    {
        path: PathConstant.SEPATU_VIEW,
        component: SepatuViewComponent,
        data: { title: 'sepatu View' }
    },
    {
        path: PathConstant.SEPATU_EDIT,
        component: SepatuEditComponent,
        data: { title: 'sepatu edit' }
    }
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
})
export class SepatuRoutingModule { }