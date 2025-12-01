namespace LEDSBOLADOS
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpDados = new System.Windows.Forms.GroupBox();
            this.txtDadoDec = new System.Windows.Forms.TextBox();
            this.lblValor = new System.Windows.Forms.Label();
            this.picLed1 = new System.Windows.Forms.PictureBox();
            this.btnLed1 = new System.Windows.Forms.Button();
            this.lblNum1 = new System.Windows.Forms.Label();
            this.picLed2 = new System.Windows.Forms.PictureBox();
            this.btnLed2 = new System.Windows.Forms.Button();
            this.lblNum2 = new System.Windows.Forms.Label();
            this.picLed3 = new System.Windows.Forms.PictureBox();
            this.btnLed3 = new System.Windows.Forms.Button();
            this.lblNum3 = new System.Windows.Forms.Label();
            this.picLed4 = new System.Windows.Forms.PictureBox();
            this.btnLed4 = new System.Windows.Forms.Button();
            this.lblNum4 = new System.Windows.Forms.Label();
            this.picLed5 = new System.Windows.Forms.PictureBox();
            this.btnLed5 = new System.Windows.Forms.Button();
            this.lblNum5 = new System.Windows.Forms.Label();
            this.picLed6 = new System.Windows.Forms.PictureBox();
            this.btnLed6 = new System.Windows.Forms.Button();
            this.lblNum6 = new System.Windows.Forms.Label();
            this.picLed7 = new System.Windows.Forms.PictureBox();
            this.btnLed7 = new System.Windows.Forms.Button();
            this.lblNum7 = new System.Windows.Forms.Label();
            this.picLed8 = new System.Windows.Forms.PictureBox();
            this.btnLed8 = new System.Windows.Forms.Button();
            this.lblNum8 = new System.Windows.Forms.Label();
            this.grpDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLed1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed8)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblTitulo.Location = new System.Drawing.Point(20, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(285, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Painel de Controle LEDs";
            // 
            // grpDados
            // 
            this.grpDados.Controls.Add(this.txtDadoDec);
            this.grpDados.Controls.Add(this.lblValor);
            this.grpDados.ForeColor = System.Drawing.Color.White;
            this.grpDados.Location = new System.Drawing.Point(25, 220);
            this.grpDados.Name = "grpDados";
            this.grpDados.Size = new System.Drawing.Size(750, 80);
            this.grpDados.TabIndex = 10;
            this.grpDados.TabStop = false;
            this.grpDados.Text = "Monitoramento do Byte";
            // 
            // txtDadoDec
            // 
            this.txtDadoDec.BackColor = System.Drawing.Color.Black;
            this.txtDadoDec.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.txtDadoDec.ForeColor = System.Drawing.Color.Lime;
            this.txtDadoDec.Location = new System.Drawing.Point(150, 26);
            this.txtDadoDec.Name = "txtDadoDec";
            this.txtDadoDec.ReadOnly = true;
            this.txtDadoDec.Size = new System.Drawing.Size(100, 29);
            this.txtDadoDec.TabIndex = 0;
            this.txtDadoDec.Text = "0";
            this.txtDadoDec.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            
            this.lblValor.AutoSize = true;
            this.lblValor.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblValor.Location = new System.Drawing.Point(30, 30);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(109, 21);
            this.lblValor.TabIndex = 1;
            this.lblValor.Text = "Valor Decimal:";
             
            this.lblNum8.Text = "7";
            this.lblNum8.Location = new System.Drawing.Point(40, 70); // Posição 1
            this.lblNum8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNum8.AutoSize = true;
            this.Controls.Add(this.lblNum8);

            this.picLed8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLed8.Location = new System.Drawing.Point(25, 90);
            this.picLed8.Name = "picLed8";
            this.picLed8.Size = new System.Drawing.Size(50, 50);
            this.picLed8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.picLed8);

            this.btnLed8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLed8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLed8.ForeColor = System.Drawing.Color.White;
            this.btnLed8.Location = new System.Drawing.Point(25, 150);
            this.btnLed8.Name = "btnLed8";
            this.btnLed8.Size = new System.Drawing.Size(50, 30);
            this.btnLed8.Text = "ON";
            this.btnLed8.UseVisualStyleBackColor = false;
            this.btnLed8.Click += new System.EventHandler(this.btnLed8_Click);
            this.Controls.Add(this.btnLed8);

            
            this.lblNum7.Text = "6";
            this.lblNum7.Location = new System.Drawing.Point(140, 70); // Posição 2
            this.lblNum7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNum7.AutoSize = true;
            this.Controls.Add(this.lblNum7);

            this.picLed7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLed7.Location = new System.Drawing.Point(125, 90);
            this.picLed7.Name = "picLed7";
            this.picLed7.Size = new System.Drawing.Size(50, 50);
            this.picLed7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.picLed7);

            this.btnLed7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLed7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLed7.ForeColor = System.Drawing.Color.White;
            this.btnLed7.Location = new System.Drawing.Point(125, 150);
            this.btnLed7.Name = "btnLed7";
            this.btnLed7.Size = new System.Drawing.Size(50, 30);
            this.btnLed7.Text = "ON";
            this.btnLed7.UseVisualStyleBackColor = false;
            this.btnLed7.Click += new System.EventHandler(this.btnLed7_Click);
            this.Controls.Add(this.btnLed7);

           
            this.lblNum6.Text = "5";
            this.lblNum6.Location = new System.Drawing.Point(240, 70);
            this.lblNum6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNum6.AutoSize = true;
            this.Controls.Add(this.lblNum6);

            this.picLed6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLed6.Location = new System.Drawing.Point(225, 90);
            this.picLed6.Name = "picLed6";
            this.picLed6.Size = new System.Drawing.Size(50, 50);
            this.picLed6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.picLed6);

            this.btnLed6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLed6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLed6.ForeColor = System.Drawing.Color.White;
            this.btnLed6.Location = new System.Drawing.Point(225, 150);
            this.btnLed6.Name = "btnLed6";
            this.btnLed6.Size = new System.Drawing.Size(50, 30);
            this.btnLed6.Text = "ON";
            this.btnLed6.UseVisualStyleBackColor = false;
            this.btnLed6.Click += new System.EventHandler(this.btnLed6_Click);
            this.Controls.Add(this.btnLed6);

            
            this.lblNum5.Text = "4";
            this.lblNum5.Location = new System.Drawing.Point(340, 70);
            this.lblNum5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNum5.AutoSize = true;
            this.Controls.Add(this.lblNum5);

            this.picLed5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLed5.Location = new System.Drawing.Point(325, 90);
            this.picLed5.Name = "picLed5";
            this.picLed5.Size = new System.Drawing.Size(50, 50);
            this.picLed5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.picLed5);

            this.btnLed5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLed5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLed5.ForeColor = System.Drawing.Color.White;
            this.btnLed5.Location = new System.Drawing.Point(325, 150);
            this.btnLed5.Name = "btnLed5";
            this.btnLed5.Size = new System.Drawing.Size(50, 30);
            this.btnLed5.Text = "ON";
            this.btnLed5.UseVisualStyleBackColor = false;
            this.btnLed5.Click += new System.EventHandler(this.btnLed5_Click);
            this.Controls.Add(this.btnLed5);

            
            this.lblNum4.Text = "3";
            this.lblNum4.Location = new System.Drawing.Point(440, 70);
            this.lblNum4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNum4.AutoSize = true;
            this.Controls.Add(this.lblNum4);

            this.picLed4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLed4.Location = new System.Drawing.Point(425, 90);
            this.picLed4.Name = "picLed4";
            this.picLed4.Size = new System.Drawing.Size(50, 50);
            this.picLed4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.picLed4);

            this.btnLed4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLed4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLed4.ForeColor = System.Drawing.Color.White;
            this.btnLed4.Location = new System.Drawing.Point(425, 150);
            this.btnLed4.Name = "btnLed4";
            this.btnLed4.Size = new System.Drawing.Size(50, 30);
            this.btnLed4.Text = "ON";
            this.btnLed4.UseVisualStyleBackColor = false;
            this.btnLed4.Click += new System.EventHandler(this.btnLed4_Click);
            this.Controls.Add(this.btnLed4);

            
            this.lblNum3.Text = "2";
            this.lblNum3.Location = new System.Drawing.Point(540, 70);
            this.lblNum3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNum3.AutoSize = true;
            this.Controls.Add(this.lblNum3);

            this.picLed3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLed3.Location = new System.Drawing.Point(525, 90);
            this.picLed3.Name = "picLed3";
            this.picLed3.Size = new System.Drawing.Size(50, 50);
            this.picLed3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.picLed3);

            this.btnLed3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLed3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLed3.ForeColor = System.Drawing.Color.White;
            this.btnLed3.Location = new System.Drawing.Point(525, 150);
            this.btnLed3.Name = "btnLed3";
            this.btnLed3.Size = new System.Drawing.Size(50, 30);
            this.btnLed3.Text = "ON";
            this.btnLed3.UseVisualStyleBackColor = false;
            this.btnLed3.Click += new System.EventHandler(this.btnLed3_Click);
            this.Controls.Add(this.btnLed3);

           
            this.lblNum2.Text = "1";
            this.lblNum2.Location = new System.Drawing.Point(640, 70);
            this.lblNum2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNum2.AutoSize = true;
            this.Controls.Add(this.lblNum2);

            this.picLed2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLed2.Location = new System.Drawing.Point(625, 90);
            this.picLed2.Name = "picLed2";
            this.picLed2.Size = new System.Drawing.Size(50, 50);
            this.picLed2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.picLed2);

            this.btnLed2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLed2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLed2.ForeColor = System.Drawing.Color.White;
            this.btnLed2.Location = new System.Drawing.Point(625, 150);
            this.btnLed2.Name = "btnLed2";
            this.btnLed2.Size = new System.Drawing.Size(50, 30);
            this.btnLed2.Text = "ON";
            this.btnLed2.UseVisualStyleBackColor = false;
            this.btnLed2.Click += new System.EventHandler(this.btnLed2_Click);
            this.Controls.Add(this.btnLed2);

            
            this.lblNum1.Text = "0";
            this.lblNum1.Location = new System.Drawing.Point(740, 70);
            this.lblNum1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNum1.AutoSize = true;
            this.Controls.Add(this.lblNum1);

            this.picLed1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLed1.Location = new System.Drawing.Point(725, 90);
            this.picLed1.Name = "picLed1";
            this.picLed1.Size = new System.Drawing.Size(50, 50);
            this.picLed1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.picLed1);

            this.btnLed1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLed1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLed1.ForeColor = System.Drawing.Color.White;
            this.btnLed1.Location = new System.Drawing.Point(725, 150);
            this.btnLed1.Name = "btnLed1";
            this.btnLed1.Size = new System.Drawing.Size(50, 30);
            this.btnLed1.Text = "ON";
            this.btnLed1.UseVisualStyleBackColor = false;
            this.btnLed1.Click += new System.EventHandler(this.btnLed1_Click);
            this.Controls.Add(this.btnLed1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(840, 320);
            this.Controls.Add(this.grpDados);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNum1);
            this.Controls.Add(this.picLed1);
            this.Controls.Add(this.btnLed1);
            this.Controls.Add(this.lblNum2);
            this.Controls.Add(this.picLed2);
            this.Controls.Add(this.btnLed2);
            this.Controls.Add(this.lblNum3);
            this.Controls.Add(this.picLed3);
            this.Controls.Add(this.btnLed3);
            this.Controls.Add(this.lblNum4);
            this.Controls.Add(this.picLed4);
            this.Controls.Add(this.btnLed4);
            this.Controls.Add(this.lblNum5);
            this.Controls.Add(this.picLed5);
            this.Controls.Add(this.btnLed5);
            this.Controls.Add(this.lblNum6);
            this.Controls.Add(this.picLed6);
            this.Controls.Add(this.btnLed6);
            this.Controls.Add(this.lblNum7);
            this.Controls.Add(this.picLed7);
            this.Controls.Add(this.btnLed7);
            this.Controls.Add(this.lblNum8);
            this.Controls.Add(this.picLed8);
            this.Controls.Add(this.btnLed8);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Controle de Porta Paralela - Arquitetura de Bits";
            this.grpDados.ResumeLayout(false);
            this.grpDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLed1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLed8)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.TextBox txtDadoDec;

      
        private System.Windows.Forms.Label lblNum1;
        private System.Windows.Forms.PictureBox picLed1;
        private System.Windows.Forms.Button btnLed1;

        private System.Windows.Forms.Label lblNum2;
        private System.Windows.Forms.PictureBox picLed2;
        private System.Windows.Forms.Button btnLed2;

        private System.Windows.Forms.Label lblNum3;
        private System.Windows.Forms.PictureBox picLed3;
        private System.Windows.Forms.Button btnLed3;

        private System.Windows.Forms.Label lblNum4;
        private System.Windows.Forms.PictureBox picLed4;
        private System.Windows.Forms.Button btnLed4;

        private System.Windows.Forms.Label lblNum5;
        private System.Windows.Forms.PictureBox picLed5;
        private System.Windows.Forms.Button btnLed5;

        private System.Windows.Forms.Label lblNum6;
        private System.Windows.Forms.PictureBox picLed6;
        private System.Windows.Forms.Button btnLed6;

        private System.Windows.Forms.Label lblNum7;
        private System.Windows.Forms.PictureBox picLed7;
        private System.Windows.Forms.Button btnLed7;

        private System.Windows.Forms.Label lblNum8;
        private System.Windows.Forms.PictureBox picLed8;
        private System.Windows.Forms.Button btnLed8;
    }
}

