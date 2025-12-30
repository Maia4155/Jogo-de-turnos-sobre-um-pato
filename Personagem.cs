using System;

namespace Projeto_2
{
    public class Personagem
    {
        public string Nome;
        public string NomeD;
        public string NomeE;
        public string NomeJ;
        public string NomeP;
        public int Vidap;
        public int VidaJ;
        public int VidaE;
        public int VidaP;
        public int VidaD;
        public void Player()
        {
            int vidap = 180;
            this.Vidap = vidap;
            Console.Write("Prezado jogador, por favor digite o nome do seu personagem: ");
            this.Nome = Console.ReadLine();
        }
        public void Inimigo()
        {

            int vidai = 80;
            this.VidaJ = vidai;
            this.NomeJ = "Jardineiro";

            int vidai2 = 70;
            this.VidaD = vidai2;
            this.NomeD = "Dono da Casa";

            int vidai3 = 60;
            this.VidaE = vidai3;
            this.NomeE = "Esposa do dono";

            int vidai4 = 90;
            this.VidaP = vidai4;
            this.NomeP = "Pato traidor";
        }
    }
}
