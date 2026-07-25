import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';

import { CidadeSeletorComponent } from './cidade-seletor.component';

@NgModule({
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  declarations: [CidadeSeletorComponent],
  exports: [CidadeSeletorComponent]
})
export class CidadeSeletorModule { }
