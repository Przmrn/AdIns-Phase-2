import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UcTemplateModule } from '@adins/uctemplate';
import { SepatuRoutingModule } from './sepatu-routing.module';
import { SepatuPagingComponent } from './sepatu-paging/sepatu-paging.component';
import { SepatuViewComponent } from './sepatu-view/sepatu-view.component';
import { SepatuEditComponent } from './sepatu-edit/sepatu-edit.component';

@NgModule({
    declarations: [
        SepatuPagingComponent, 
        SepatuViewComponent, 
        SepatuEditComponent
    ],
    imports: [
        CommonModule,
        SepatuRoutingModule,
        UcTemplateModule
    ]
})
export class SepatuModule { }