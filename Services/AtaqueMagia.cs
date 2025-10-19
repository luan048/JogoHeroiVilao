using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JogoHeroiVilao.Interfaces;

namespace Jogo.Services;

public class AtaqueMagia : IAtacar
{
    public int Atacar()
    {
        Console.WriteLine();
        Console.WriteLine("Ataque de magia com 100 de dano");
        return 100;
    }
}