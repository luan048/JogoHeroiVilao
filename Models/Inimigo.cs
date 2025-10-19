using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Jogo.Models;

public class Inimigo
{
    public string NomeInimigo { get; set; }
    public int Hp { get; private set; } = 250;
    public Inimigo(string nomeInimigo)
    {
        NomeInimigo = nomeInimigo;
    }

    public void DiminuiHpComDanoRecebido(int danoRecebido)
    {
        Hp -= danoRecebido;
    }
}