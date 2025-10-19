using System;
using Jogo.Models;
using Jogo.Services;
using JogoHeroiVilao.Interfaces;

namespace Jogo;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Informe o nome do inimigo: ");
        string nomeInimigo = Console.ReadLine();
        Inimigo inimigo = new Inimigo(nomeInimigo);

        Console.Write("Informe o nome do heroi: ");
        string nomeHeroi = Console.ReadLine();
        Heroi heroi = new Heroi(nomeHeroi);

        while (inimigo.Hp > 0)
        {

            Console.WriteLine();
            Console.WriteLine("[1] - Espada");
            Console.WriteLine("[2] - Magia");
            Console.WriteLine("[3] - Arco");

            Console.WriteLine();
            Console.Write("Informe qual ataque você deseja: ");
            string tipoAtaque = Console.ReadLine();

            switch (tipoAtaque)
            {
                case "1":
                    IAtacar ataqueEspada = new AtaqueEspada();
                    var processarEspada = new GerenciadorBatalha(ataqueEspada);
                    inimigo.DiminuiHpComDanoRecebido(processarEspada.GerenciarBatalha());

                    Console.WriteLine($"O inimigo {inimigo.NomeInimigo} está com HP atual de {(inimigo.Hp < 0 ? 0 : inimigo.Hp)}");
                    break;
                case "2":
                    IAtacar ataqueMagia = new AtaqueMagia();
                    var processarMagia = new GerenciadorBatalha(ataqueMagia);
                    inimigo.DiminuiHpComDanoRecebido(processarMagia.GerenciarBatalha());

                    Console.WriteLine($"O inimigo {inimigo.NomeInimigo} está com o HP atual de {(inimigo.Hp < 0 ? 0 : inimigo.Hp)}");
                    break;
                case "3":
                    IAtacar ataqueArco = new AtaqueArco();
                    var processarArco = new GerenciadorBatalha(ataqueArco);
                    inimigo.DiminuiHpComDanoRecebido(processarArco.GerenciarBatalha());

                    Console.WriteLine($"O inimigo {inimigo.NomeInimigo} está com o HP atual de {(inimigo.Hp < 0 ? 0 : inimigo.Hp)}");
                    break;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"O heroi {heroi.NomeHeroi} venceu a batalha!");
    }
}