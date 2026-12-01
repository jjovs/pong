using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace PongSimples
{
    // Interface gráfica: botões, teclado e desenho. As regras ficam na classe Jogo.
    public partial class FormPrincipal : Form
    {
        private Jogo jogo;
        private Thread threadJogo;
        private object trava = new object();    // protege o objeto "jogo" (usado por 2 threads)

        // volatile: valores lidos por uma thread e alterados pela outra
        private volatile bool rodando = true;   // false = a thread deve terminar
        private volatile bool pausado = true;   // true = a thread não atualiza o jogo
        private volatile bool teclaW, teclaS, teclaCima, teclaBaixo;

        public FormPrincipal()
        {
            InitializeComponent();
            jogo = new Jogo(pnlCampo.ClientSize.Width, pnlCampo.ClientSize.Height);
            Desenhar();
        }

        // ================= THREAD DO JOGO =================

        private void LoopDoJogo()
        {
            while (rodando)
            {
                if (pausado)
                {
                    Thread.Sleep(50);       // pausado: só espera, sem mexer no jogo
                    continue;
                }

                lock (trava)
                {
                    jogo.Atualizar(teclaW, teclaS, teclaCima, teclaBaixo);

                    if (jogo.Vencedor != null)
                        pausado = true;     // alguém fez 5 pontos: para a partida
                }

                // Esta thread NÃO pode mexer nos controles da tela.
                // BeginInvoke pede para a thread da interface executar Desenhar().
                BeginInvoke(new Action(Desenhar));

                Thread.Sleep(16);           // ~60 atualizações por segundo
            }
        }

        // Roda na thread da interface: posiciona os elementos e atualiza os textos
        private void Desenhar()
        {
            if (IsDisposed)
                return;

            lock (trava)
            {
                pnlBola.Location = new Point(jogo.Bola.X, jogo.Bola.Y);
                pnlRaquete1.Location = new Point(jogo.Jogador1.Raquete.X, jogo.Jogador1.Raquete.Y);
                pnlRaquete2.Location = new Point(jogo.Jogador2.Raquete.X, jogo.Jogador2.Raquete.Y);

                lblPlacar.Text = $"{jogo.Jogador1.Nome}: {jogo.Jogador1.Pontos}     x     {jogo.Jogador2.Nome}: {jogo.Jogador2.Pontos}";

                if (jogo.Vencedor != null)
                    lblMensagem.Text = $"{jogo.Vencedor.Nome} venceu! Clique em Iniciar para jogar de novo.";
                else if (pausado)
                    lblMensagem.Text = "Clique em Iniciar Jogo";
                else
                    lblMensagem.Text = "";
            }
        }

        // ================= BOTÕES =================

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            lock (trava)
            {
                if (jogo.Vencedor != null)
                    jogo.Reiniciar();       // partida acabou: começa uma nova
            }

            pausado = false;

            if (threadJogo == null)         // cria a thread só na primeira vez
            {
                threadJogo = new Thread(LoopDoJogo);
                threadJogo.IsBackground = true;
                threadJogo.Start();
            }

            Desenhar();
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            pausado = true;
            Desenhar();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            pausado = true;
            lock (trava)
            {
                jogo.Reiniciar();
            }
            Desenhar();
        }

        // ================= TECLADO =================

        // Tecla pressionada. Usamos ProcessCmdKey porque, se usássemos KeyDown,
        // as setas seriam "roubadas" pelos botões para trocar o foco.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.W) { teclaW = true; return true; }
            if (keyData == Keys.S) { teclaS = true; return true; }
            if (keyData == Keys.Up) { teclaCima = true; return true; }
            if (keyData == Keys.Down) { teclaBaixo = true; return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Tecla solta (KeyPreview = true no formulário)
        private void FormPrincipal_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) teclaW = false;
            if (e.KeyCode == Keys.S) teclaS = false;
            if (e.KeyCode == Keys.Up) teclaCima = false;
            if (e.KeyCode == Keys.Down) teclaBaixo = false;
        }

        // ================= ENCERRAMENTO =================

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            rodando = false;                // avisa a thread para sair do while
            if (threadJogo != null)
                threadJogo.Join();          // espera a thread terminar
        }
    }
}
