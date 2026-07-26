using ClosedXML.Excel;
using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Interfaces;
using Fretefy.Test.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Fretefy.Test.Infra.Exportacao
{
    /// <summary>
    /// Gera a exportação da listagem de regiões em XLSX com duas abas: um resumo por região e
    /// um detalhamento com uma linha por cidade, mais conveniente para filtros e tabelas dinâmicas.
    /// </summary>
    public class RegiaoExcelExportador : IRegiaoExportador
    {
        private const string ContentTypeXlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        private static readonly XLColor CorCabecalho = XLColor.FromHtml("#0F3F5F");

        public ArquivoExportado Exportar(IEnumerable<Regiao> regioes)
        {
            var lista = (regioes ?? Enumerable.Empty<Regiao>())
                .OrderBy(regiao => regiao.Nome)
                .ToList();

            using (var workbook = new XLWorkbook())
            {
                PreencherResumo(workbook.Worksheets.Add("Regiões"), lista);
                PreencherDetalhamento(workbook.Worksheets.Add("Regiões x Cidades"), lista);

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    var nomeArquivo = $"regioes_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    return new ArquivoExportado(nomeArquivo, ContentTypeXlsx, stream.ToArray());
                }
            }
        }

        private static void PreencherResumo(IXLWorksheet planilha, IReadOnlyCollection<Regiao> regioes)
        {
            AplicarCabecalho(planilha, "Região", "Situação", "Qtd. de cidades", "Cidades", "Criada em", "Atualizada em");
            AplicarLarguras(planilha, 32, 12, 16, 70, 20, 20);

            var linha = 2;
            foreach (var regiao in regioes)
            {
                planilha.Cell(linha, 1).Value = regiao.Nome;
                planilha.Cell(linha, 2).Value = regiao.Ativa ? "Ativa" : "Inativa";
                planilha.Cell(linha, 3).Value = regiao.Cidades.Count;
                planilha.Cell(linha, 4).Value = string.Join("; ", DescreverCidades(regiao));
                PreencherData(planilha.Cell(linha, 5), regiao.DataCriacao);
                PreencherData(planilha.Cell(linha, 6), regiao.DataAlteracao);

                linha++;
            }

            Finalizar(planilha, linha, colunas: 6);
        }

        private static void PreencherDetalhamento(IXLWorksheet planilha, IReadOnlyCollection<Regiao> regioes)
        {
            AplicarCabecalho(planilha, "Região", "Situação", "Cidade", "UF");
            AplicarLarguras(planilha, 32, 12, 32, 8);

            var linha = 2;
            foreach (var regiao in regioes)
            {
                foreach (var cidade in OrdenarCidades(regiao))
                {
                    planilha.Cell(linha, 1).Value = regiao.Nome;
                    planilha.Cell(linha, 2).Value = regiao.Ativa ? "Ativa" : "Inativa";
                    planilha.Cell(linha, 3).Value = cidade.Nome?.Trim();
                    planilha.Cell(linha, 4).Value = cidade.UF?.Trim().ToUpperInvariant();

                    linha++;
                }
            }

            Finalizar(planilha, linha, colunas: 4);
        }

        private static IEnumerable<string> DescreverCidades(Regiao regiao)
        {
            return OrdenarCidades(regiao).Select(cidade => $"{cidade.Nome?.Trim()}/{cidade.UF?.Trim().ToUpperInvariant()}");
        }

        private static IEnumerable<Cidade> OrdenarCidades(Regiao regiao)
        {
            return regiao.Cidades
                .Where(vinculo => vinculo.Cidade != null)
                .Select(vinculo => vinculo.Cidade)
                .OrderBy(cidade => cidade.Nome);
        }

        private static void PreencherData(IXLCell celula, DateTime? valor)
        {
            if (!valor.HasValue)
                return;

            celula.Value = valor.Value.ToLocalTime();
            celula.Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
        }

        private static void AplicarCabecalho(IXLWorksheet planilha, params string[] titulos)
        {
            for (var coluna = 0; coluna < titulos.Length; coluna++)
                planilha.Cell(1, coluna + 1).Value = titulos[coluna];

            var cabecalho = planilha.Range(1, 1, 1, titulos.Length);
            cabecalho.Style.Font.Bold = true;
            cabecalho.Style.Font.FontColor = XLColor.White;
            cabecalho.Style.Fill.BackgroundColor = CorCabecalho;
        }

        /// <summary>
        /// As larguras são definidas explicitamente em vez de AdjustToContents porque o cálculo
        /// automático do ClosedXML depende de System.Drawing/libgdiplus, indisponível em Linux e macOS.
        /// </summary>
        private static void AplicarLarguras(IXLWorksheet planilha, params double[] larguras)
        {
            for (var coluna = 0; coluna < larguras.Length; coluna++)
                planilha.Column(coluna + 1).Width = larguras[coluna];
        }

        private static void Finalizar(IXLWorksheet planilha, int proximaLinha, int colunas)
        {
            planilha.SheetView.FreezeRows(1);
            planilha.Range(1, 1, Math.Max(proximaLinha - 1, 1), colunas).SetAutoFilter();
        }
    }
}
