import { Cidade } from './cidade.model';

export interface Regiao {
  id: string;
  nome: string;
  ativa: boolean;
  dataCriacao: string;
  dataAlteracao: string | null;
  cidades: Cidade[];
}

/** Payload enviado à API na criação e na edição de uma região. */
export interface SalvarRegiao {
  nome: string;
  cidadeIds: string[];
}

export interface FiltroRegiao {
  termo?: string;
  ativa?: boolean;
}
