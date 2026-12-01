namespace PongSimples
{
    // Controla as regras: movimento, colisões, pontuação e fim da partida.
    // Não sabe nada sobre a tela (quem desenha é o FormPrincipal).
    public class Jogo
    {
        public const int PontosParaVencer = 5;

        public int LarguraCampo { get; private set; }
        public int AlturaCampo { get; private set; }

        public Bola Bola { get; private set; }
        public Jogador Jogador1 { get; private set; }
        public Jogador Jogador2 { get; private set; }
        public Jogador Vencedor { get; private set; }   // null enquanto ninguém venceu

        public Jogo(int larguraCampo, int alturaCampo)
        {
            LarguraCampo = larguraCampo;
            AlturaCampo = alturaCampo;

            Raquete raquete1 = new Raquete(20, 10, 80, 7, alturaCampo);
            Raquete raquete2 = new Raquete(larguraCampo - 30, 10, 80, 7, alturaCampo);

            Jogador1 = new Jogador("Jogador 1", raquete1);
            Jogador2 = new Jogador("Jogador 2", raquete2);
            Bola = new Bola(12);

            Bola.Centralizar(LarguraCampo, AlturaCampo);
        }

        // Um passo do jogo. Chamado várias vezes por segundo pela thread do jogo.
        public void Atualizar(bool teclaW, bool teclaS, bool teclaCima, bool teclaBaixo)
        {
            // 1) Raquetes
            if (teclaW) Jogador1.Raquete.Subir();
            if (teclaS) Jogador1.Raquete.Descer();
            if (teclaCima) Jogador2.Raquete.Subir();
            if (teclaBaixo) Jogador2.Raquete.Descer();

            // 2) Bola
            Bola.Mover();

            // 3) Bordas de cima e de baixo: inverte a direção vertical
            if (Bola.Y <= 0)
                Bola.InverterVertical(0);
            else if (Bola.Y + Bola.Tamanho >= AlturaCampo)
                Bola.InverterVertical(AlturaCampo - Bola.Tamanho);

            // 4) Raquetes: inverte a direção horizontal
            Raquete r1 = Jogador1.Raquete;
            Raquete r2 = Jogador2.Raquete;

            if (Bola.VelocidadeX < 0 && Bola.Area.IntersectsWith(r1.Area))
                Bola.InverterHorizontal(r1.X + r1.Largura);

            if (Bola.VelocidadeX > 0 && Bola.Area.IntersectsWith(r2.Area))
                Bola.InverterHorizontal(r2.X - Bola.Tamanho);

            // 5) Pontos: a bola passou de uma das raquetes
            if (Bola.X + Bola.Tamanho < 0)
                MarcarPonto(Jogador2);
            else if (Bola.X > LarguraCampo)
                MarcarPonto(Jogador1);
        }

        private void MarcarPonto(Jogador jogador)
        {
            jogador.MarcarPonto();

            if (jogador.Pontos >= PontosParaVencer)
                Vencedor = jogador;

            Bola.Centralizar(LarguraCampo, AlturaCampo);   // volta ao centro com nova direção
        }

        // Zera o placar e coloca tudo na posição inicial
        public void Reiniciar()
        {
            Jogador1.ZerarPontos();
            Jogador2.ZerarPontos();
            Jogador1.Raquete.VoltarAoCentro();
            Jogador2.Raquete.VoltarAoCentro();
            Bola.Centralizar(LarguraCampo, AlturaCampo);
            Vencedor = null;
        }
    }
}
