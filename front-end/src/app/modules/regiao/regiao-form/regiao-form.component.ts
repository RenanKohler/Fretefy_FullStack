import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { of } from 'rxjs';
import { finalize, switchMap } from 'rxjs/operators';

import { Regiao } from '../../../shared/models/regiao.model';
import { RegiaoService } from '../../../shared/services/regiao.service';
import { mensagemDeErro } from '../../../shared/utils/erro.util';
import { aoMenosUmaCidade, semCidadesDuplicadas } from '../validators/regiao.validators';

/**
 * Usado tanto no cadastro quanto na edição: a diferença é apenas a rota, que informa (ou não)
 * o id da região a ser carregada.
 */
@Component({
  selector: 'app-regiao-form',
  templateUrl: './regiao-form.component.html',
  styleUrls: ['./regiao-form.component.scss']
})
export class RegiaoFormComponent implements OnInit {

  form: FormGroup;
  regiao: Regiao;
  erro: string;
  carregando = true;
  salvando = false;

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly regiaoService: RegiaoService,
    private readonly route: ActivatedRoute,
    private readonly router: Router
  ) { }

  get edicao(): boolean {
    return !!this.regiao;
  }

  get nome(): FormControl {
    return this.form.get('nome') as FormControl;
  }

  get cidades(): FormArray {
    return this.form.get('cidades') as FormArray;
  }

  ngOnInit(): void {
    this.form = this.formBuilder.group({
      nome: ['', [Validators.required, Validators.maxLength(200)]],
      cidades: this.formBuilder.array([], [aoMenosUmaCidade, semCidadesDuplicadas])
    });

    this.route.paramMap.pipe(
      switchMap(parametros => {
        const id = parametros.get('id');
        return id ? this.regiaoService.obter(id) : of(null as Regiao);
      })
    ).subscribe(
      regiao => this.preencher(regiao),
      erro => {
        this.erro = mensagemDeErro(erro, 'Não foi possível carregar a região.');
        this.carregando = false;
      }
    );
  }

  adicionarCidade(cidadeId: string = null): void {
    this.cidades.push(new FormControl(cidadeId, Validators.required));
  }

  removerCidade(indice: number): void {
    this.cidades.removeAt(indice);

    if (!this.cidades.length) {
      this.adicionarCidade();
    }

    this.cidades.markAsTouched();
  }

  /** Ids já escolhidos nas outras linhas, para que o seletor não ofereça cidades repetidas. */
  cidadesIndisponiveis(indice: number): string[] {
    return this.cidades.controls
      .filter((_, posicao) => posicao !== indice)
      .map(controle => controle.value)
      .filter(valor => !!valor);
  }

  salvar(): void {
    this.erro = null;
    this.form.markAllAsTouched();

    if (this.form.invalid) {
      return;
    }

    const dados = {
      nome: this.nome.value,
      cidadeIds: this.cidades.controls.map(controle => controle.value as string)
    };

    const requisicao = this.edicao
      ? this.regiaoService.atualizar(this.regiao.id, dados)
      : this.regiaoService.criar(dados);

    this.salvando = true;

    requisicao.pipe(finalize(() => this.salvando = false)).subscribe(
      () => this.router.navigate(['/regiao']),
      erro => this.erro = mensagemDeErro(erro, 'Não foi possível salvar a região.')
    );
  }

  private preencher(regiao: Regiao): void {
    this.regiao = regiao;
    this.carregando = false;

    while (this.cidades.length) {
      this.cidades.removeAt(0);
    }

    if (!regiao) {
      this.adicionarCidade();
      return;
    }

    this.nome.setValue(regiao.nome);
    regiao.cidades.forEach(cidade => this.adicionarCidade(cidade.id));
  }
}
