using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JogoHeroiVilao.Interfaces;

namespace Jogo.Services;

public class AtaqueEspada : IAtacar
{
    public int Atacar()
    {
        Console.WriteLine();
        Console.WriteLine("Ataque de espada com dano de 50");
        return 50;
    }
}