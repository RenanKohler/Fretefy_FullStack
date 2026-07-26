import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { environment } from '../../../environments/environment';
import { Arquivo } from '../models/arquivo.model';
import { FiltroRegiao, Regiao, SalvarRegiao } from '../models/regiao.model';

/**
 * Único ponto de comunicação com os endpoints de região. Os componentes nunca falam
 * diretamente com o HttpClient.
 */
@Injectable({ providedIn: 'root' })
export class RegiaoService {

  private readonly url = `${environment.apiUrl}/regiao`;

  constructor(private readonly http: HttpClient) { }

  listar(filtro: FiltroRegiao = {}): Observable<Regiao[]> {
    return this.http.get<Regiao[]>(this.url, { params: this.montarParametros(filtro) });
  }

  obter(id: string): Observable<Regiao> {
    return this.http.get<Regiao>(`${this.url}/${id}`);
  }

  criar(regiao: SalvarRegiao): Observable<Regiao> {
    return this.http.post<Regiao>(this.url, regiao);
  }

  atualizar(id: string, regiao: SalvarRegiao): Observable<Regiao> {
    return this.http.put<Regiao>(`${this.url}/${id}`, regiao);
  }

  alterarSituacao(id: string, ativa: boolean): Observable<Regiao> {
    return this.http.patch<Regiao>(`${this.url}/${id}/situacao`, { ativa });
  }

  remover(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  /**
   * Baixa a planilha da listagem. O nome do arquivo é lido do header Content-Disposition
   * (exposto pelo CORS da API) para preservar o nome definido no back-end.
   */
  exportar(filtro: FiltroRegiao = {}): Observable<Arquivo> {
    return this.http
      .get(`${this.url}/exportar`, {
        params: this.montarParametros(filtro),
        responseType: 'blob',
        observe: 'response'
      })
      .pipe(map(resposta => ({
        nome: this.extrairNomeDoArquivo(resposta),
        conteudo: resposta.body
      })));
  }

  private montarParametros(filtro: FiltroRegiao): HttpParams {
    let params = new HttpParams();

    if (filtro.termo) {
      params = params.set('terms', filtro.termo.trim());
    }

    if (filtro.ativa !== undefined && filtro.ativa !== null) {
      params = params.set('ativa', String(filtro.ativa));
    }

    return params;
  }

  private extrairNomeDoArquivo(resposta: HttpResponse<Blob>): string {
    const header = resposta.headers.get('Content-Disposition') || '';
    const nome = /filename="?([^";]+)"?/i.exec(header);

    return nome ? decodeURIComponent(nome[1]) : 'regioes.xlsx';
  }
}
