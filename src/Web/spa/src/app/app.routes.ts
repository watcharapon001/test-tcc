import { Routes } from '@angular/router';
import { ListItemComponent } from './features/products/list-item/list-item';

export const routes: Routes = [
  { path: '', redirectTo: 'products', pathMatch: 'full' },
  { path: 'products', component: ListItemComponent },
];
