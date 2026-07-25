import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { shareReplay } from 'rxjs/operators';

import { environment } from '../../../environments/environment';
import { Cidade } from '../models/cidade.model';

@Injectable({ providedIn: 'root' })
export class CidadeService {

  private readonly url = `${environment.apiUrl}/cidade`;

  /**
   * A lista completa é um cadastro estável e é consultada por vários seletores na mesma tela,
   * então o resultado é compartilhado entre os assinantes em vez de gerar uma requisição por select.
   */
  private cidades$: Observable<Cidade[]>;

  constructor(private readonly http: HttpClient) { }

  listar(): Observable<Cidade[]> {
    if (!this.cidades$) {
      this.cidades$ = this.http.get<Cidade[]>(this.url).pipe(shareReplay(1));
    }

    return this.cidades$;
  }

  buscar(termo: string): Observable<Cidade[]> {
    return this.http.get<Cidade[]>(this.url, { params: new HttpParams().set('terms', termo) });
  }

  listarPorUf(uf: string): Observable<Cidade[]> {
    return this.http.get<Cidade[]>(this.url, { params: new HttpParams().set('uf', uf) });
  }
}
