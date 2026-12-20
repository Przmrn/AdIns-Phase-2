import { TemplateNavigationGuard } from './template-navigation.guard';
import { Routes } from '@angular/router';
import { PathConstant } from '../PathConstant';
import { UcTemplateComponent } from '@adins/uctemplate';

//Route for content layout with sidebar, navbar and footer.
export const Full_ROUTES: Routes = [
  // Compatibility routes for links stored in the Payment and Collection templates.
  {
    path: 'Payment/Payment-Detail',
    component: UcTemplateComponent,
    canActivate: [TemplateNavigationGuard],
    data: { destination: '/Agreement/Payment-input' },
    pathMatch: 'full'
  },
  {
    path: 'Collection/Collection-Input',
    component: UcTemplateComponent,
    canActivate: [TemplateNavigationGuard],
    data: { destination: '/Agreement/Col-input' },
    pathMatch: 'full'
  },
  {
    path: 'Collection/Collection-Detail',
    component: UcTemplateComponent,
    canActivate: [TemplateNavigationGuard],
    data: { destination: '/Agreement/Col-input' },
    pathMatch: 'full'
  },
  {
    path: 'Collection/Collection-Paging',
    component: UcTemplateComponent,
    canActivate: [TemplateNavigationGuard],
    data: { destination: '/Agreement/Col-paging' },
    pathMatch: 'full'
  },
  {
    path: 'Agreement/AgrmntMgmnt-Paging',
    component: UcTemplateComponent,
    canActivate: [TemplateNavigationGuard],
    data: { destination: '/Agreement/AgrmntMgmt-paging' },
    pathMatch: 'full'
  },
  {
    path: 'BREAD/:page',
    component: UcTemplateComponent
  },
  {
    path: PathConstant.LR_DASHBOARD,
    loadChildren: () => import('app/dashboard/dashboard.module').then(m => m.DashboardModule)
  },
  // {
  //   path: PathConstant.LR_FORMS,
  //   loadChildren: () => import('app/forms/forms.module').then(m => m.FormModule)
  // },
  {
    path: PathConstant.LR_COMPNT,
    loadChildren: () => import('app/components/ui-components.module').then(m => m.UIComponentsModule)
  },
  
  {
    path: PathConstant.LR_PAGES,
    loadChildren: () => import('app/pages/full-pages/full-pages.module').then(m => m.FullPagesModule)
  },
  {
    path: PathConstant.LR_ERROR,
    loadChildren: () => import('app/error-page/error-page.module').then(m => m.ErrorPageModule)
  },
  {
    path: PathConstant.LR_INTEGRATION,
    loadChildren: () => import('app/integration/integration.module').then(m => m.IntegrationModule)
  },
  {
    path: PathConstant.AGREEMENT,
    loadChildren: () => import('app/components/agreement/agreement.module').then(m => m.AgreementModule)
  },
  

  // dynamic import remote module

];
