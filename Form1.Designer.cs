namespace Triângulos
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnVerificar = new Button();
            btnLimpar = new Button();
            btnSair = new Button();
            inputNumber1 = new TextBox();
            inputNumber2 = new TextBox();
            inputNumber3 = new TextBox();
            labelNumber1 = new Label();
            labelNumber2 = new Label();
            labelNumber3 = new Label();
            imgClassificacaoLados = new PictureBox();
            imgClassificacaoAngulos = new PictureBox();
            txtClassificacaoLados = new Label();
            txtClassificacaoAngulos = new Label();
            ((System.ComponentModel.ISupportInitialize)imgClassificacaoLados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgClassificacaoAngulos).BeginInit();
            SuspendLayout();
            // 
            // btnVerificar
            // 
            btnVerificar.BackColor = SystemColors.ButtonFace;
            btnVerificar.FlatStyle = FlatStyle.Flat;
            btnVerificar.ForeColor = SystemColors.ButtonFace;
            btnVerificar.Image = (Image)resources.GetObject("btnVerificar.Image");
            btnVerificar.Location = new Point(12, 353);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(85, 85);
            btnVerificar.TabIndex = 0;
            btnVerificar.TextAlign = ContentAlignment.BottomCenter;
            btnVerificar.TextImageRelation = TextImageRelation.ImageAboveText;
            btnVerificar.UseVisualStyleBackColor = false;
            btnVerificar.Click += btnVerificar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = SystemColors.ButtonFace;
            btnLimpar.FlatStyle = FlatStyle.Flat;
            btnLimpar.ForeColor = SystemColors.ButtonFace;
            btnLimpar.Image = (Image)resources.GetObject("btnLimpar.Image");
            btnLimpar.Location = new Point(103, 353);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(85, 85);
            btnLimpar.TabIndex = 1;
            btnLimpar.TextAlign = ContentAlignment.BottomCenter;
            btnLimpar.TextImageRelation = TextImageRelation.ImageAboveText;
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnSair
            // 
            btnSair.BackColor = SystemColors.ButtonFace;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.ForeColor = SystemColors.ButtonFace;
            btnSair.Image = (Image)resources.GetObject("btnSair.Image");
            btnSair.Location = new Point(194, 353);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(85, 85);
            btnSair.TabIndex = 2;
            btnSair.TextAlign = ContentAlignment.BottomCenter;
            btnSair.TextImageRelation = TextImageRelation.ImageAboveText;
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // inputNumber1
            // 
            inputNumber1.Location = new Point(112, 136);
            inputNumber1.Name = "inputNumber1";
            inputNumber1.Size = new Size(105, 23);
            inputNumber1.TabIndex = 3;
            // 
            // inputNumber2
            // 
            inputNumber2.Location = new Point(112, 184);
            inputNumber2.Name = "inputNumber2";
            inputNumber2.Size = new Size(105, 23);
            inputNumber2.TabIndex = 4;
            // 
            // inputNumber3
            // 
            inputNumber3.Location = new Point(112, 230);
            inputNumber3.Name = "inputNumber3";
            inputNumber3.Size = new Size(105, 23);
            inputNumber3.TabIndex = 5;
            // 
            // labelNumber1
            // 
            labelNumber1.AutoSize = true;
            labelNumber1.Location = new Point(25, 139);
            labelNumber1.Name = "labelNumber1";
            labelNumber1.Size = new Size(84, 15);
            labelNumber1.TabIndex = 6;
            labelNumber1.Text = "Primeiro Lado:";
            // 
            // labelNumber2
            // 
            labelNumber2.AutoSize = true;
            labelNumber2.Location = new Point(25, 187);
            labelNumber2.Name = "labelNumber2";
            labelNumber2.Size = new Size(86, 15);
            labelNumber2.TabIndex = 7;
            labelNumber2.Text = "Segundo Lado:";
            // 
            // labelNumber3
            // 
            labelNumber3.AutoSize = true;
            labelNumber3.Location = new Point(25, 233);
            labelNumber3.Name = "labelNumber3";
            labelNumber3.Size = new Size(80, 15);
            labelNumber3.TabIndex = 8;
            labelNumber3.Text = "Terceiro Lado:";
            // 
            // imgClassificacaoLados
            // 
            imgClassificacaoLados.Image = Properties.Resources.equilatero;
            imgClassificacaoLados.Location = new Point(239, 12);
            imgClassificacaoLados.Name = "imgClassificacaoLados";
            imgClassificacaoLados.Size = new Size(247, 248);
            imgClassificacaoLados.TabIndex = 9;
            imgClassificacaoLados.TabStop = false;
            // 
            // imgClassificacaoAngulos
            // 
            imgClassificacaoAngulos.Image = Properties.Resources.equilatero;
            imgClassificacaoAngulos.Location = new Point(504, 12);
            imgClassificacaoAngulos.Name = "imgClassificacaoAngulos";
            imgClassificacaoAngulos.Size = new Size(247, 248);
            imgClassificacaoAngulos.TabIndex = 10;
            imgClassificacaoAngulos.TabStop = false;
            // 
            // txtClassificacaoLados
            // 
            txtClassificacaoLados.AutoSize = true;
            txtClassificacaoLados.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClassificacaoLados.Location = new Point(270, 263);
            txtClassificacaoLados.Name = "txtClassificacaoLados";
            txtClassificacaoLados.Size = new Size(203, 20);
            txtClassificacaoLados.TabIndex = 11;
            txtClassificacaoLados.Text = "Classificação Triângulo Lados";
            txtClassificacaoLados.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtClassificacaoAngulos
            // 
            txtClassificacaoAngulos.AutoSize = true;
            txtClassificacaoAngulos.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClassificacaoAngulos.Location = new Point(519, 263);
            txtClassificacaoAngulos.Name = "txtClassificacaoAngulos";
            txtClassificacaoAngulos.Size = new Size(218, 20);
            txtClassificacaoAngulos.TabIndex = 12;
            txtClassificacaoAngulos.Text = "Classificação Triângulo Angulos";
            txtClassificacaoAngulos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(772, 450);
            Controls.Add(txtClassificacaoAngulos);
            Controls.Add(txtClassificacaoLados);
            Controls.Add(imgClassificacaoAngulos);
            Controls.Add(imgClassificacaoLados);
            Controls.Add(labelNumber3);
            Controls.Add(labelNumber2);
            Controls.Add(labelNumber1);
            Controls.Add(inputNumber3);
            Controls.Add(inputNumber2);
            Controls.Add(inputNumber1);
            Controls.Add(btnSair);
            Controls.Add(btnLimpar);
            Controls.Add(btnVerificar);
            Name = "Form1";
            Text = "Triângulos";
            ((System.ComponentModel.ISupportInitialize)imgClassificacaoLados).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgClassificacaoAngulos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVerificar;
        private Button btnLimpar;
        private Button btnSair;
        private TextBox inputNumber1;
        private TextBox inputNumber2;
        private TextBox inputNumber3;
        private Label labelNumber1;
        private Label labelNumber2;
        private Label labelNumber3;
        private PictureBox imgClassificacaoLados;
        private PictureBox imgClassificacaoAngulos;
        private Label txtClassificacaoLados;
        private Label txtClassificacaoAngulos;
    }
}
