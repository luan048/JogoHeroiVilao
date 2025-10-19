using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Jogo.Models;

public class Heroi
{
    public string NomeHeroi { get; set; }
    public Heroi(string nomeHeroi)
    {
        NomeHeroi = nomeHeroi;
    }
}