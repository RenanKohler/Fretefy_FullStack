import { RouterModule, Routes } from '@angular/router';

import { RegiaoFormComponent } from './regiao-form/regiao-form.component';
import { RegiaoListaComponent } from './regiao-lista/regiao-lista.component';

const routes: Routes = [
  {
    path: '',
    component: RegiaoListaComponent
  },
  {
    path: 'novo',
    component: RegiaoFormComponent
  },
  {
    // O mesmo componente atende cadastro e edição; a rota é quem informa qual região carregar.
    path: ':id',
    component: RegiaoFormComponent
  }
];

export const RegiaoRoutingModule = RouterModule.forChild(routes);
