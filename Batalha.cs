using System;

namespace Projeto_2
{
    internal class Batalha
    {
        public void IniciarBatalha()
        {
            var personagens = new Personagem();
            personagens.Player();
            personagens.Inimigo();
            int vidaPlayer = personagens.Vidap;
            int vidaD = personagens.VidaD;
            int vidaE = personagens.VidaE;
            int vidaJ = personagens.VidaJ;
            int vidaP = personagens.VidaP;
            string nomePlayer = personagens.Nome;
            string nomeJ = personagens.NomeJ;
            string nomeE = personagens.NomeE;
            string nomeD = personagens.NomeD;
            string nomeP = personagens.NomeP;
            Console.WriteLine($"Você é um pato, humilde, mas ambicioso. Porém quando a esposa do Dono da Casa que você invadiu viu você pegando o pudim que ela fez...\nA batalha começou! Seu primeiro inimigo é {nomeE}");
            int turno = 1;
            while (vidaPlayer > 0 && vidaE > 0)
            {
                Console.WriteLine($"Turno {turno}! Vez do {nomePlayer}\nEscolha seu ataque:\n1-Espadada (16Da)\n2-Voadora (14Da)\n3-Lançarescudo (15Da)");
                switch (int.TryParse(Console.ReadLine(), out int ataquePlayer) ? ataquePlayer : 0)
                {
                    case 1:
                        vidaE -= 16;
                        Console.WriteLine($"{nomePlayer} usou Espadada! Vida do {nomeE}: {vidaE}");
                        break;
                    case 2:
                        vidaE -= 14;
                        Console.WriteLine($"{nomePlayer} usou Voadora! Vida do {nomeE}: {vidaE}");
                        break;
                    case 3:
                        vidaE -= 15;
                        Console.WriteLine($"{nomePlayer} usou Lançar Escudo! Vida do {nomeE}: {vidaE}");
                        break;
                    default:
                        Console.WriteLine("Ataque inválido! O inimigo aproveita a falha para atacar.");
                        break;
                }
                if (vidaE <= 0)
                {
                    Console.WriteLine($"{nomePlayer} venceu a batalha!");
                    break;
                }
                else
                {
                    Random rand = new Random();
                    int ataqueInimigo = rand.Next(1, 4);
                    switch (ataqueInimigo)
                    {
                        case 1:
                            vidaPlayer -= 12;
                            Console.WriteLine($"{nomeE} usou Tapa! Vida de {nomePlayer}: {vidaPlayer}");
                            break;
                        case 2:
                            vidaPlayer -= 13;
                            Console.WriteLine($"{nomeE} usou Vassourada! Vida de {nomePlayer}: {vidaPlayer}");
                            break;
                        case 3:
                            vidaPlayer -= 11;
                            Console.WriteLine($"{nomeE} usou Grito! Vida de {nomePlayer}: {vidaPlayer}");
                            break;
                    }
                    if (vidaPlayer <= 0)
                    {
                        Console.WriteLine($"A {nomeE} venceu a batalha!");
                        break;
                    }
                }

                turno++;
            }
            vidaPlayer = vidaPlayer + 50 % vidaPlayer;
            Console.WriteLine($"Parece que você se feriu, ainda bem que tem o pudim para se recuperar... curou 50% de vida: {vidaPlayer}");
            if (vidaPlayer > 0)
            {
                Console.WriteLine($"Seu próximo inimigo é {nomeE}");
                while (vidaPlayer > 0 && vidaD > 0)
                {
                    Console.WriteLine($"Turno {turno}! Vez do {nomePlayer}\nEscolha seu ataque:\n1-Espadada (16Da)\n2-Voadora (14Da)\n3-Lançarescudo (15Da)");
                    switch (int.TryParse(Console.ReadLine(), out int ataquePlayer) ? ataquePlayer : 0)
                    {
                        case 1:
                            vidaD -= 16;
                            Console.WriteLine($"{nomePlayer} usou Espadada! Vida do {nomeD}: {vidaD}");
                            break;
                        case 2:
                            vidaD -= 14;
                            Console.WriteLine($"{nomePlayer} usou Voadora! Vida do {nomeD}: {vidaD}");
                            break;
                        case 3:
                            vidaD -= 15;
                            Console.WriteLine($"{nomePlayer} usou Lançar Escudo! Vida do {nomeD}: {vidaD}");
                            break;
                        default:
                            Console.WriteLine("Ataque inválido! O inimigo aproveita a falha para atacar.");
                            break;
                    }
                    if (vidaD <= 0)
                    {
                        Console.WriteLine($"{nomePlayer} venceu a batalha!");
                        break;
                    }
                    else
                    {
                        Random rand = new Random();
                        int ataqueInimigo = rand.Next(1, 4);
                        switch (ataqueInimigo)
                        {
                            case 1:
                                vidaPlayer -= 13;
                                Console.WriteLine($"{nomeD} usou Soco! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                            case 2:
                                vidaPlayer -= 14;
                                Console.WriteLine($"{nomeD} usou Chute! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                            case 3:
                                vidaPlayer -= 12;
                                Console.WriteLine($"{nomeD} usou Joelhada! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                        }
                        if (vidaPlayer <= 0)
                        {
                            Console.WriteLine($"O {nomeD} venceu a batalha!");
                            break;
                        }
                    }

                    turno++;
                }
            }
            else
            {
                return;
            }
            if (vidaPlayer > 0)
            {
                Console.WriteLine($"Seu último inimigo é {nomeJ}");
                while (vidaPlayer > 0 && vidaJ > 0)
                {
                    Console.WriteLine($"Turno {turno}! Vez do {nomePlayer}\nEscolha seu ataque:\n1-Espadada (16Da)\n2-Voadora (14Da)\n3-Lançarescudo (15Da)");
                    switch (int.TryParse(Console.ReadLine(), out int ataquePlayer) ? ataquePlayer : 0)
                    {
                        case 1:
                            vidaJ -= 16;
                            Console.WriteLine($"{nomePlayer} usou Espadada! Vida do {nomeJ}: {vidaJ}");
                            break;
                        case 2:
                            vidaJ -= 14;
                            Console.WriteLine($"{nomePlayer} usou Voadora! Vida do {nomeJ}: {vidaJ}");
                            break;
                        case 3:
                            vidaJ -= 15;
                            Console.WriteLine($"{nomePlayer} usou Lançar Escudo! Vida do {nomeJ}: {vidaJ}");
                            break;
                        default:
                            Console.WriteLine("Ataque inválido! O inimigo aproveita a falha para atacar.");
                            break;
                    }
                    if (vidaJ <= 0)
                    {
                        Console.WriteLine($"{nomePlayer} venceu a batalha!");
                        break;
                    }
                    else
                    {
                        Random rand = new Random();
                        int ataqueInimigo = rand.Next(1, 4);
                        switch (ataqueInimigo)
                        {
                            case 1:
                                vidaPlayer -= 13;
                                Console.WriteLine($"{nomeJ} usou Soprador! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                            case 2:
                                vidaPlayer -= 15;
                                Console.WriteLine($"{nomeJ} usou tesourada! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                            case 3:
                                vidaPlayer -= 14;
                                Console.WriteLine($"{nomeJ} usou Pá na Cara! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                        }
                        if (vidaPlayer <= 0)
                        {
                            Console.WriteLine($"O {nomeJ} venceu a batalha!");
                            break;
                        }
                    }

                    turno++;
                }
            }
            else
            {
                return;
            }
            if (vidaPlayer > 0)
            {
                Console.WriteLine($"Espera... Outro pato?? Um {nomeP}");
                while (vidaPlayer > 0 && vidaP > 0)
                {
                    Console.WriteLine($"Turno {turno}! Vez do {nomePlayer}\nEscolha seu ataque:\n1-Espadada (16Da)\n2-Voadora (14Da)\n3-Lançarescudo (15Da)");
                    switch (int.TryParse(Console.ReadLine(), out int ataquePlayer) ? ataquePlayer : 0)
                    {
                        case 1:
                            vidaP -= 16;
                            Console.WriteLine($"{nomePlayer} usou Espadada! Vida do {nomeP}: {vidaP}");
                            break;
                        case 2:
                            vidaP -= 14;
                            Console.WriteLine($"{nomePlayer} usou Voadora! Vida do {nomeP}: {vidaP}");
                            break;
                        case 3:
                            vidaP -= 15;
                            Console.WriteLine($"{nomePlayer} usou Lançar Escudo! Vida do {nomeP}: {vidaP}");
                            break;
                        default:
                            Console.WriteLine("Ataque inválido! O inimigo aproveita a falha para atacar.");
                            break;
                    }
                    if (vidaP <= 0)
                    {
                        Console.WriteLine($"{nomePlayer} venceu a batalha, fugiu do jardim e ainda comeu o tão sonhado pudim!");
                        break;
                    }
                    else
                    {
                        Random rand = new Random();
                        int ataqueInimigo = rand.Next(1, 4);
                        switch (ataqueInimigo)
                        {
                            case 1:
                                vidaPlayer -= 16;
                                Console.WriteLine($"{nomeP} usou Machadada! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                            case 2:
                                vidaPlayer -= 14;
                                Console.WriteLine($"{nomeP} usou Mata Leão! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                            case 3:
                                vidaPlayer -= 15;
                                Console.WriteLine($"{nomeP} usou Arremessar Escudo! Vida de {nomePlayer}: {vidaPlayer}");
                                break;
                        }
                        if (vidaPlayer <= 0)
                        {
                            Console.WriteLine($"O {nomeP} venceu a batalha e conseguiu comer todo o pudim de {nomePlayer}!");
                            break;
                        }
                    }

                    turno++;
                }
            }
        }
    }
}
