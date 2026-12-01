namespace PongSimples
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnPausar = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.lblPlacar = new System.Windows.Forms.Label();
            this.pnlCampo = new System.Windows.Forms.Panel();
            this.pnlBola = new System.Windows.Forms.Panel();
            this.pnlRaquete1 = new System.Windows.Forms.Panel();
            this.pnlRaquete2 = new System.Windows.Forms.Panel();
            this.pnlLinhaCentro = new System.Windows.Forms.Panel();
            this.lblMensagem = new System.Windows.Forms.Label();
            this.pnlCampo.SuspendLayout();
            this.SuspendLayout();
            //
            // btnIniciar
            //
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnIniciar.ForeColor = System.Drawing.Color.White;
            this.btnIniciar.Location = new System.Drawing.Point(10, 10);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(110, 30);
            this.btnIniciar.TabIndex = 0;
            this.btnIniciar.TabStop = false;
            this.btnIniciar.Text = "Iniciar Jogo";
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            //
            // btnPausar
            //
            this.btnPausar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPausar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPausar.ForeColor = System.Drawing.Color.White;
            this.btnPausar.Location = new System.Drawing.Point(130, 10);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(110, 30);
            this.btnPausar.TabIndex = 1;
            this.btnPausar.TabStop = false;
            this.btnPausar.Text = "Pausar Jogo";
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            //
            // btnReiniciar
            //
            this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReiniciar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnReiniciar.ForeColor = System.Drawing.Color.White;
            this.btnReiniciar.Location = new System.Drawing.Point(250, 10);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(110, 30);
            this.btnReiniciar.TabIndex = 2;
            this.btnReiniciar.TabStop = false;
            this.btnReiniciar.Text = "Reiniciar Jogo";
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            //
            // lblPlacar
            //
            this.lblPlacar.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblPlacar.ForeColor = System.Drawing.Color.White;
            this.lblPlacar.Location = new System.Drawing.Point(370, 10);
            this.lblPlacar.Name = "lblPlacar";
            this.lblPlacar.Size = new System.Drawing.Size(420, 30);
            this.lblPlacar.TabIndex = 3;
            this.lblPlacar.Text = "Jogador 1: 0     x     Jogador 2: 0";
            this.lblPlacar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlCampo
            //
            this.pnlCampo.BackColor = System.Drawing.Color.Black;
            this.pnlCampo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCampo.Controls.Add(this.pnlBola);
            this.pnlCampo.Controls.Add(this.pnlRaquete1);
            this.pnlCampo.Controls.Add(this.pnlRaquete2);
            this.pnlCampo.Controls.Add(this.pnlLinhaCentro);
            this.pnlCampo.Controls.Add(this.lblMensagem);
            this.pnlCampo.Location = new System.Drawing.Point(0, 50);
            this.pnlCampo.Name = "pnlCampo";
            this.pnlCampo.Size = new System.Drawing.Size(800, 450);
            this.pnlCampo.TabIndex = 4;
            //
            // pnlBola
            //
            this.pnlBola.BackColor = System.Drawing.Color.White;
            this.pnlBola.Location = new System.Drawing.Point(393, 218);
            this.pnlBola.Name = "pnlBola";
            this.pnlBola.Size = new System.Drawing.Size(12, 12);
            this.pnlBola.TabIndex = 0;
            //
            // pnlRaquete1
            //
            this.pnlRaquete1.BackColor = System.Drawing.Color.White;
            this.pnlRaquete1.Location = new System.Drawing.Point(20, 184);
            this.pnlRaquete1.Name = "pnlRaquete1";
            this.pnlRaquete1.Size = new System.Drawing.Size(10, 80);
            this.pnlRaquete1.TabIndex = 1;
            //
            // pnlRaquete2
            //
            this.pnlRaquete2.BackColor = System.Drawing.Color.White;
            this.pnlRaquete2.Location = new System.Drawing.Point(768, 184);
            this.pnlRaquete2.Name = "pnlRaquete2";
            this.pnlRaquete2.Size = new System.Drawing.Size(10, 80);
            this.pnlRaquete2.TabIndex = 2;
            //
            // pnlLinhaCentro
            //
            this.pnlLinhaCentro.BackColor = System.Drawing.Color.Gray;
            this.pnlLinhaCentro.Location = new System.Drawing.Point(398, 0);
            this.pnlLinhaCentro.Name = "pnlLinhaCentro";
            this.pnlLinhaCentro.Size = new System.Drawing.Size(2, 450);
            this.pnlLinhaCentro.TabIndex = 3;
            //
            // lblMensagem
            //
            this.lblMensagem.BackColor = System.Drawing.Color.Black;
            this.lblMensagem.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblMensagem.ForeColor = System.Drawing.Color.White;
            this.lblMensagem.Location = new System.Drawing.Point(100, 120);
            this.lblMensagem.Name = "lblMensagem";
            this.lblMensagem.Size = new System.Drawing.Size(600, 30);
            this.lblMensagem.TabIndex = 4;
            this.lblMensagem.Text = "Clique em Iniciar Jogo";
            this.lblMensagem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // FormPrincipal
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.pnlCampo);
            this.Controls.Add(this.lblPlacar);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnPausar);
            this.Controls.Add(this.btnIniciar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pong - Jogador 1: W/S | Jogador 2: Setas | Vence quem fizer 5 pontos";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormPrincipal_FormClosing);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.FormPrincipal_KeyUp);
            this.pnlCampo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Label lblPlacar;
        private System.Windows.Forms.Panel pnlCampo;
        private System.Windows.Forms.Panel pnlBola;
        private System.Windows.Forms.Panel pnlRaquete1;
        private System.Windows.Forms.Panel pnlRaquete2;
        private System.Windows.Forms.Panel pnlLinhaCentro;
        private System.Windows.Forms.Label lblMensagem;
    }
}
