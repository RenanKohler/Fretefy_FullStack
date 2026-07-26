import { HttpErrorResponse } from '@angular/common/http';

/**
 * A API responde os erros de negócio no formato { mensagem }. Aqui essa mensagem é extraída
 * para exibição, com um texto de fallback para falhas de rede.
 */
export function mensagemDeErro(erro: unknown, padrao = 'Não foi possível concluir a operação.'): string {
  if (erro instanceof HttpErrorResponse) {
    if (erro.status === 0) {
      return 'Não foi possível conectar à API. Verifique se o back-end está em execução.';
    }

    if (erro.error && typeof erro.error.mensagem === 'string') {
      return erro.error.mensagem;
    }
  }

  return padrao;
}
