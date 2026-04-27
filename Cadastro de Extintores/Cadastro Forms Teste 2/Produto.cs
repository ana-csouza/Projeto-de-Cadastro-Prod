using System;
using System.Collections.Generic;
using System.Text;

namespace Cadastro_de_Extintores
{
    internal class Produto
    {
            public int Id { get; set; }
            public string Codigo { get; set; }
            public string Descricao { get; set; }
            public int Quantidade { get; set; }
            public decimal Preco { get; set; }
            public char Ativo { get; set; }
    }

}
