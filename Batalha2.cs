using System;

namespace Projeto_2
{
    internal class Batalha2
    {
        Random rand = new Random();

        public void IniciarBatalha()
        {
            var p = new Personagem();
            p.Player();
            p.Inimigo();

            int vidaPlayer = p.Vidap;
            int turno = 1;

            vidaPlayer = Lutar("Dono da Casa", p.NomeD, ref vidaPlayer, p.VidaD, turno);
            if (vidaPlayer <= 0) return;

            vidaPlayer = Lutar("Esposa do dono", p.NomeE, ref vidaPlayer, p.VidaE, turno);
            if (vidaPlayer <= 0) return;

            vidaPlayer = Lutar("Jardineiro", p.NomeJ, ref vidaPlayer, p.VidaJ, turno);
            if (vidaPlayer <= 0) return;

            LutarFinal(p.NomeP, ref vidaPlayer, p.VidaP, turno);
        }

        int Lutar(string titulo, string inimigo, ref int vidaPlayer, int vidaInimigo, int turno)
        {
            Console.WriteLine($"\nSeu inimigo é {inimigo}");

            while (vidaPlayer > 0 && vidaInimigo > 0)
            {
                Console.WriteLine($"\nTurno {turno} - Sua vez");
                vidaInimigo -= AtaquePlayer(inimigo);

                if (vidaInimigo <= 0)
                {
                    Console.WriteLine("Você venceu!");
                    break;
                }

                vidaPlayer -= rand.Next(11, 16);
                Console.WriteLine($"{inimigo} atacou! Sua vida: {vidaPlayer}");
                turno++;
            }

            return vidaPlayer;
        }

        void LutarFinal(string inimigo, ref int vidaPlayer, int vidaInimigo, int turno)
        {
            Console.WriteLine($"\nEspera... outro pato?? {inimigo}");

            while (vidaPlayer > 0 && vidaInimigo > 0)
            {
                vidaInimigo -= AtaquePlayer(inimigo);

                if (vidaInimigo <= 0)
                {
                    Console.WriteLine("Você venceu e comeu o pudim!");
                    break;
                }

                vidaPlayer -= rand.Next(14, 17);
                Console.WriteLine($"{inimigo} atacou! Sua vida: {vidaPlayer}");
                turno++;
            }
        }

        int AtaquePlayer(string inimigo)
        {
            Console.WriteLine(
                "Escolha o ataque:\n" +
                "1 - Espadada (16)\n" +
                "2 - Voadora (14)\n" +
                "3 - Lançar Escudo (15)");

            int ataque = int.TryParse(Console.ReadLine(), out int a) ? a : 0;

            int dano;
            switch (ataque)
            {
                case 1:
                    dano = 16;
                    break;
                case 2:
                    dano = 14;
                    break;
                case 3:
                    dano = 15;
                    break;
                default:
                    dano = 0;
                    break;
            }

            if (dano == 0)
                Console.WriteLine("Ataque inválido!");
            else
                Console.WriteLine($"Você causou {dano} de dano em {inimigo}");

            return dano;
        }
    }
}
