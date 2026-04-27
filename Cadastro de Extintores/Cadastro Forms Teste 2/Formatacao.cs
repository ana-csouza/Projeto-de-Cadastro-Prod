using System;
using System.Collections.Generic;
using System.Text;

namespace Cadastro_de_Extintores
{
    internal static class Formatacao
    {
    public static void RedimensionarGrade(DataGridView dg, int width, int tamanhoInicialForm, string colunaAjuste)
        {
            dg.ScrollBars = ScrollBars.None;

            var zoom = Convert.ToDouble(width) / Convert.ToDouble(tamanhoInicialForm);

            int larguraTotalColunas = 0;

            for (int i = 0; i < dg.Columns.Count; i++)
            {
                if (dg.Columns[i].Visible == true)
                {
                    var largura = Convert.ToInt32(Convert.ToDouble(dg.Columns[i].Tag) * zoom);
                    larguraTotalColunas += largura;
                    dg.Columns[i].Width = largura;
                }
            }

            if (width - larguraTotalColunas > 110)
                dg.Columns[colunaAjuste].Width = dg.Columns[colunaAjuste].Width + (width - larguraTotalColunas - 110);

            dg.ScrollBars = ScrollBars.Both;
        }

        public static void AjustarLarguraColunasGrade(DataGridView dg)
        {
            dg.ScrollBars = ScrollBars.None;

            var font = dg.DefaultCellStyle.Font;

            for (int r = 0; r < dg.Rows.Count; r++)
            {
                int col = 0;
                Size sizeResult = new Size(1, 1);
                for (int c = 0; c < dg.Columns.Count; c++)
                {
                    if (dg.Columns[c].Visible == true)
                    {
                        col = c;
                        Size size = TextRenderer.MeasureText(dg[c, r].Value.ToString(), font);

                        if (size.Width > sizeResult.Width)
                            sizeResult.Width = size.Width;
                    }
                }
                dg.Columns[col].Width = sizeResult.Width;
            }


        }
    }
}
