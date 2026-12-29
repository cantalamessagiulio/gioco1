namespace gioco1
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_dice = new System.Windows.Forms.Button();
            this.lbl_risultato = new System.Windows.Forms.Label();
            this.btn_turno = new System.Windows.Forms.Button();
            this.lbl_turno = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pct_cavaliere2 = new System.Windows.Forms.PictureBox();
            this.pct_cavaliere1 = new System.Windows.Forms.PictureBox();
            this.pct_dice = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_cavaliere2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_cavaliere1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dice)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_dice
            // 
            this.btn_dice.Location = new System.Drawing.Point(40, 345);
            this.btn_dice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_dice.Name = "btn_dice";
            this.btn_dice.Size = new System.Drawing.Size(100, 28);
            this.btn_dice.TabIndex = 0;
            this.btn_dice.Text = "lancia";
            this.btn_dice.UseVisualStyleBackColor = true;
            this.btn_dice.Click += new System.EventHandler(this.btn_dice_Click);
            // 
            // lbl_risultato
            // 
            this.lbl_risultato.AutoSize = true;
            this.lbl_risultato.Location = new System.Drawing.Point(40, 321);
            this.lbl_risultato.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_risultato.Name = "lbl_risultato";
            this.lbl_risultato.Size = new System.Drawing.Size(56, 16);
            this.lbl_risultato.TabIndex = 2;
            this.lbl_risultato.Text = "risultato:";
            // 
            // btn_turno
            // 
            this.btn_turno.Location = new System.Drawing.Point(40, 172);
            this.btn_turno.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_turno.Name = "btn_turno";
            this.btn_turno.Size = new System.Drawing.Size(100, 28);
            this.btn_turno.TabIndex = 3;
            this.btn_turno.Text = "cambia turno";
            this.btn_turno.UseVisualStyleBackColor = true;
            this.btn_turno.Click += new System.EventHandler(this.btn_turno_Click);
            // 
            // lbl_turno
            // 
            this.lbl_turno.AutoSize = true;
            this.lbl_turno.Location = new System.Drawing.Point(40, 153);
            this.lbl_turno.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_turno.Name = "lbl_turno";
            this.lbl_turno.Size = new System.Drawing.Size(87, 16);
            this.lbl_turno.TabIndex = 4;
            this.lbl_turno.Text = "turno player 1";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::gioco1.Properties.Resources.tabellone_1;
            this.pictureBox1.Location = new System.Drawing.Point(301, 68);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(751, 471);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // pct_cavaliere2
            // 
            this.pct_cavaliere2.BackColor = System.Drawing.Color.Transparent;
            this.pct_cavaliere2.Image = global::gioco1.Properties.Resources.playerRed;
            this.pct_cavaliere2.Location = new System.Drawing.Point(329, 476);
            this.pct_cavaliere2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pct_cavaliere2.Name = "pct_cavaliere2";
            this.pct_cavaliere2.Size = new System.Drawing.Size(32, 28);
            this.pct_cavaliere2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_cavaliere2.TabIndex = 8;
            this.pct_cavaliere2.TabStop = false;
            // 
            // pct_cavaliere1
            // 
            this.pct_cavaliere1.Image = global::gioco1.Properties.Resources.playerBlue;
            this.pct_cavaliere1.Location = new System.Drawing.Point(345, 492);
            this.pct_cavaliere1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pct_cavaliere1.Name = "pct_cavaliere1";
            this.pct_cavaliere1.Size = new System.Drawing.Size(32, 28);
            this.pct_cavaliere1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_cavaliere1.TabIndex = 6;
            this.pct_cavaliere1.TabStop = false;
            // 
            // pct_dice
            // 
            this.pct_dice.Image = global::gioco1.Properties.Resources.dice6;
            this.pct_dice.Location = new System.Drawing.Point(40, 208);
            this.pct_dice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pct_dice.Name = "pct_dice";
            this.pct_dice.Size = new System.Drawing.Size(133, 97);
            this.pct_dice.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_dice.TabIndex = 1;
            this.pct_dice.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 611);
            this.Controls.Add(this.pct_cavaliere1);
            this.Controls.Add(this.pct_cavaliere2);
            this.Controls.Add(this.lbl_turno);
            this.Controls.Add(this.btn_turno);
            this.Controls.Add(this.lbl_risultato);
            this.Controls.Add(this.pct_dice);
            this.Controls.Add(this.btn_dice);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_cavaliere2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_cavaliere1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_dice;
        private System.Windows.Forms.PictureBox pct_dice;
        private System.Windows.Forms.Label lbl_risultato;
        private System.Windows.Forms.Button btn_turno;
        private System.Windows.Forms.Label lbl_turno;
        private System.Windows.Forms.PictureBox pct_cavaliere1;
        private System.Windows.Forms.PictureBox pct_cavaliere2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

