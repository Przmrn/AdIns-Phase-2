import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UcTemplateModule } from '@adins/uctemplate';
import { CollectionPagingComponent } from './collection-paging/collection-paging.component';
import { CollectionActivityComponent } from './collection-activity/collection-activity.component';

@NgModule({
    declarations: [
        CollectionPagingComponent,
        CollectionActivityComponent
    ],
    imports: [
        CommonModule,
        UcTemplateModule
        // Add this feature's routing module here after creating it.
    ]
})
export class CollectionModule { }

