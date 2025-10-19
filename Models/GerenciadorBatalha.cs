using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JogoHeroiVilao.Interfaces;

namespace Jogo.Models;

public class GerenciadorBatalha
{
    private readonly IAtacar _atacar;

    public GerenciadorBatalha(IAtacar atacar)
    {
        _atacar = atacar;
    }

    public int GerenciarBatalha()
    {
       return _atacar.Atacar();
    }
}