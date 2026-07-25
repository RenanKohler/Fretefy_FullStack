export interface Cidade {
  id: string;
  nome: string;
  uf: string;
  /** Texto pronto para exibição, no formato "Cidade/UF". */
  descricao: string;
}
