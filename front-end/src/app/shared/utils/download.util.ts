import { Arquivo } from '../models/arquivo.model';

/** Dispara o download de um arquivo recebido da API como Blob. */
export function baixarArquivo(arquivo: Arquivo): void {
  const url = window.URL.createObjectURL(arquivo.conteudo);
  const link = document.createElement('a');

  link.href = url;
  link.download = arquivo.nome;
  link.click();

  window.URL.revokeObjectURL(url);
}
