import { Component, forwardRef, Input, OnDestroy, OnInit } from '@angular/core';
import { ControlValueAccessor, FormControl, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Observable, Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

import { Cidade } from '../../shared/models/cidade.model';
import { CidadeService } from '../../shared/services/cidade.service';

/**
 * Seletor de Cidade/UF. É autônomo: busca a própria lista através do CidadeService e se integra
 * a qualquer formulário reativo por implementar ControlValueAccessor, podendo ser usado
 * com formControlName, formControl ou ngModel.
 */
@Component({
  selector: 'app-cidade-seletor',
  templateUrl: './cidade-seletor.component.html',
  styleUrls: ['./cidade-seletor.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CidadeSeletorComponent),
      multi: true
    }
  ]
})
export class CidadeSeletorComponent implements ControlValueAccessor, OnInit, OnDestroy {

  /** Ids que não podem ser escolhidos aqui por já estarem em uso em outro seletor da mesma região. */
  @Input() indisponiveis: string[] = [];

  @Input() rotulo = 'Cidade';

  readonly controle = new FormControl(null);

  cidades$: Observable<Cidade[]>;

  private readonly destruir$ = new Subject<void>();

  private aoAlterar: (valor: string) => void = () => { };
  private aoTocar: () => void = () => { };

  constructor(private readonly cidadeService: CidadeService) { }

  ngOnInit(): void {
    this.cidades$ = this.cidadeService.listar();

    this.controle.valueChanges
      .pipe(takeUntil(this.destruir$))
      .subscribe(valor => this.aoAlterar(valor));
  }

  ngOnDestroy(): void {
    this.destruir$.next();
    this.destruir$.complete();
  }

  writeValue(valor: string): void {
    this.controle.setValue(valor || null, { emitEvent: false });
  }

  registerOnChange(fn: (valor: string) => void): void {
    this.aoAlterar = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.aoTocar = fn;
  }

  setDisabledState(desabilitado: boolean): void {
    if (desabilitado) {
      this.controle.disable({ emitEvent: false });
    } else {
      this.controle.enable({ emitEvent: false });
    }
  }

  marcarComoTocado(): void {
    this.aoTocar();
  }

  estaIndisponivel(cidade: Cidade): boolean {
    return this.indisponiveis.indexOf(cidade.id) >= 0;
  }
}
