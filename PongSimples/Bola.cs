using System;
using System.Drawing;

namespace PongSimples
{
    // Representa a bola: posição, tamanho, velocidade e direção.
    public class Bola
    {
        private Random sorteio = new Random();

        public int X { get; private set; }
        public int Y { get; private set; }
        public int Tamanho { get; private set; }
        public int VelocidadeX { get; private set; }   // positivo = direita, negativo = esquerda
        public int VelocidadeY { get; private set; }   // positivo = baixo, negativo = cima

        public Bola(int tamanho)
        {
            Tamanho = tamanho;
        }

        // Retângulo usado para testar colisão
        public Rectangle Area
        {
            get { return new Rectangle(X, Y, Tamanho, Tamanho); }
        }

        // Anda um passo na direção atual
        public void Mover()
        {
            X += VelocidadeX;
            Y += VelocidadeY;
        }

        // Bateu numa raquete: inverte a direção horizontal
        public void InverterHorizontal(int novoX)
        {
            X = novoX;                  // encosta a bola na raquete para não "grudar"
            VelocidadeX = -VelocidadeX;
        }

        // Bateu na borda de cima ou de baixo: inverte a direção vertical
        public void InverterVertical(int novoY)
        {
            Y = novoY;
            VelocidadeY = -VelocidadeY;
        }

        // Volta para o centro com uma nova direção sorteada
        public void Centralizar(int larguraCampo, int alturaCampo)
        {
            X = (larguraCampo - Tamanho) / 2;
            Y = (alturaCampo - Tamanho) / 2;

            VelocidadeX = sorteio.Next(2) == 0 ? -5 : 5;      // esquerda ou direita
            VelocidadeY = sorteio.Next(2, 5);                 // 2, 3 ou 4
            if (sorteio.Next(2) == 0)
                VelocidadeY = -VelocidadeY;                   // cima ou baixo
        }
    }
}
