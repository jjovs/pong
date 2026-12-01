using System.Drawing;

namespace PongSimples
{
    // Representa a raquete de um jogador. Só anda na vertical.
    public class Raquete
    {
        private int alturaCampo;    // limite de baixo
        private int yInicial;

        public int X { get; private set; }
        public int Y { get; private set; }
        public int Largura { get; private set; }
        public int Altura { get; private set; }
        public int Velocidade { get; private set; }

        public Raquete(int x, int largura, int altura, int velocidade, int alturaCampo)
        {
            X = x;
            Largura = largura;
            Altura = altura;
            Velocidade = velocidade;
            this.alturaCampo = alturaCampo;
            yInicial = (alturaCampo - altura) / 2;   // começa no meio
            Y = yInicial;
        }

        public Rectangle Area
        {
            get { return new Rectangle(X, Y, Largura, Altura); }
        }

        public void Subir()
        {
            Y -= Velocidade;
            if (Y < 0)
                Y = 0;                          // não passa da borda de cima
        }

        public void Descer()
        {
            Y += Velocidade;
            if (Y + Altura > alturaCampo)
                Y = alturaCampo - Altura;       // não passa da borda de baixo
        }

        public void VoltarAoCentro()
        {
            Y = yInicial;
        }
    }
}
