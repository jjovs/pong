namespace PongSimples
{
    // Representa um jogador: nome, pontuação e a raquete que ele controla.
    public class Jogador
    {
        public string Nome { get; private set; }
        public int Pontos { get; private set; }
        public Raquete Raquete { get; private set; }   // associação: o jogador TEM uma raquete

        public Jogador(string nome, Raquete raquete)
        {
            Nome = nome;
            Raquete = raquete;
            Pontos = 0;
        }

        public void MarcarPonto()
        {
            Pontos++;
        }

        public void ZerarPontos()
        {
            Pontos = 0;
        }
    }
}
