import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

import { CidadeSeletorModule } from '../../components/cidade-seletor/cidade-seletor.module';
import { RegiaoFormComponent } from './regiao-form/regiao-form.component';
import { RegiaoListaComponent } from './regiao-lista/regiao-lista.component';
import { RegiaoRoutingModule } from './regiao.routing';

@NgModule({
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule,
    CidadeSeletorModule,

    RegiaoRoutingModule
  ],
  declarations: [
    RegiaoListaComponent,
    RegiaoFormComponent
  ]
})
export class RegiaoModule { }
