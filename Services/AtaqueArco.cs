using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JogoHeroiVilao.Interfaces;

namespace Jogo.Services;

public class AtaqueArco : IAtacar
{
    public int Atacar()
    {
        Console.WriteLine();
        Console.WriteLine("Ataque de arco com 30 de dano");
        return 30;
    }
}