import { Component, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { BehaviorSubject, combineLatest, Observable, of } from 'rxjs';
import { catchError, debounceTime, distinctUntilChanged, finalize, startWith, switchMap } from 'rxjs/operators';

import { Regiao } from '../../../shared/models/regiao.model';
import { RegiaoService } from '../../../shared/services/regiao.service';
import { baixarArquivo } from '../../../shared/utils/download.util';
import { mensagemDeErro } from '../../../shared/utils/erro.util';

@Component({
  selector: 'app-regiao-lista',
  templateUrl: './regiao-lista.component.html',
  styleUrls: ['./regiao-lista.component.scss']
})
export class RegiaoListaComponent implements OnInit {

  readonly termo = new FormControl('');

  /** Consumido no template com o pipe async, sem subscribe manual nem unsubscribe. */
  regioes$: Observable<Regiao[]>;

  erro: string;
  exportando = false;

  /** Dispara uma nova busca sempre que a listagem precisa ser recarregada. */
  private readonly atualizar$ = new BehaviorSubject<void>(undefined);

  constructor(private readonly regiaoService: RegiaoService) { }

  ngOnInit(): void {
    this.regioes$ = combineLatest([
      this.termo.valueChanges.pipe(
        startWith(this.termo.value as string),
        debounceTime(300),
        distinctUntilChanged()
      ),
      this.atualizar$
    ]).pipe(
      switchMap(([termo]) => this.regiaoService.listar({ termo }).pipe(
        catchError(erro => {
          this.erro = mensagemDeErro(erro, 'Não foi possível carregar as regiões.');
          return of([] as Regiao[]);
        })
      ))
    );
  }

  alterarSituacao(regiao: Regiao): void {
    this.erro = null;

    this.regiaoService.alterarSituacao(regiao.id, !regiao.ativa).subscribe(
      () => this.atualizar$.next(),
      erro => this.erro = mensagemDeErro(erro, 'Não foi possível alterar a situação da região.')
    );
  }

  exportar(): void {
    this.erro = null;
    this.exportando = true;

    this.regiaoService.exportar({ termo: this.termo.value })
      .pipe(finalize(() => this.exportando = false))
      .subscribe(
        arquivo => baixarArquivo(arquivo),
        erro => this.erro = mensagemDeErro(erro, 'Não foi possível exportar as regiões.')
      );
  }

  descreverCidades(regiao: Regiao): string {
    return regiao.cidades.map(cidade => cidade.descricao).join(', ');
  }

  identificar(_indice: number, regiao: Regiao): string {
    return regiao.id;
  }
}
