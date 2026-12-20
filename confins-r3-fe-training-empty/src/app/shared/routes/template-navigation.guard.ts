import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, UrlTree } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class TemplateNavigationGuard implements CanActivate {
  constructor(private router: Router) {}

  canActivate(route: ActivatedRouteSnapshot): UrlTree {
    return this.router.createUrlTree([route.data['destination']], {
      queryParams: route.queryParams,
      fragment: route.fragment
    });
  }
}
