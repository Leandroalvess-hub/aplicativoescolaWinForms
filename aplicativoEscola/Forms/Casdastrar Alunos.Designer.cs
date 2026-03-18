namespace aplicativoEscola.Forms
{
    partial class cadastrarAluno
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtnomeAluno = new System.Windows.Forms.TextBox();
            this.btncasdastrarAluno = new System.Windows.Forms.Button();
            this.lblnomeAluno = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtemailaluno = new System.Windows.Forms.TextBox();
            this.lbl = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtnomeResponsavel = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtdataNascimentoAluno = new System.Windows.Forms.MaskedTextBox();
            this.txtcpfAluno = new System.Windows.Forms.MaskedTextBox();
            this.txttelefoneResponsavel = new System.Windows.Forms.MaskedTextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(248, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(328, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "Casdatrar Alunos";
            // 
            // txtnomeAluno
            // 
            this.txtnomeAluno.Location = new System.Drawing.Point(12, 151);
            this.txtnomeAluno.Name = "txtnomeAluno";
            this.txtnomeAluno.Size = new System.Drawing.Size(176, 20);
            this.txtnomeAluno.TabIndex = 1;
            // 
            // btncasdastrarAluno
            // 
            this.btncasdastrarAluno.Location = new System.Drawing.Point(652, 329);
            this.btncasdastrarAluno.Name = "btncasdastrarAluno";
            this.btncasdastrarAluno.Size = new System.Drawing.Size(114, 23);
            this.btncasdastrarAluno.TabIndex = 4;
            this.btncasdastrarAluno.Text = "Casdastar Aluno";
            this.btncasdastrarAluno.UseVisualStyleBackColor = true;
            this.btncasdastrarAluno.Click += new System.EventHandler(this.btncasdastrarAluno_Click);
            // 
            // lblnomeAluno
            // 
            this.lblnomeAluno.AutoSize = true;
            this.lblnomeAluno.ForeColor = System.Drawing.SystemColors.Control;
            this.lblnomeAluno.Location = new System.Drawing.Point(12, 106);
            this.lblnomeAluno.Name = "lblnomeAluno";
            this.lblnomeAluno.Size = new System.Drawing.Size(35, 13);
            this.lblnomeAluno.TabIndex = 5;
            this.lblnomeAluno.Text = "Nome";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(12, 207);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Data de Nascimento";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(12, 298);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "CPF ";
            // 
            // txtemailaluno
            // 
            this.txtemailaluno.Location = new System.Drawing.Point(386, 151);
            this.txtemailaluno.Name = "txtemailaluno";
            this.txtemailaluno.Size = new System.Drawing.Size(169, 20);
            this.txtemailaluno.TabIndex = 8;
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.ForeColor = System.Drawing.SystemColors.Control;
            this.lbl.Location = new System.Drawing.Point(383, 106);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(35, 13);
            this.lbl.TabIndex = 9;
            this.lbl.Text = "E-mail";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(383, 207);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Nome do Responsavel";
            // 
            // txtnomeResponsavel
            // 
            this.txtnomeResponsavel.Location = new System.Drawing.Point(386, 249);
            this.txtnomeResponsavel.Name = "txtnomeResponsavel";
            this.txtnomeResponsavel.Size = new System.Drawing.Size(169, 20);
            this.txtnomeResponsavel.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.Control;
            this.label5.Location = new System.Drawing.Point(383, 298);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Telefone do Responsavel";
            // 
            // txtdataNascimentoAluno
            // 
            this.txtdataNascimentoAluno.Location = new System.Drawing.Point(15, 248);
            this.txtdataNascimentoAluno.Mask = "00/00/0000";
            this.txtdataNascimentoAluno.Name = "txtdataNascimentoAluno";
            this.txtdataNascimentoAluno.Size = new System.Drawing.Size(100, 20);
            this.txtdataNascimentoAluno.TabIndex = 14;
            // 
            // txtcpfAluno
            // 
            this.txtcpfAluno.Location = new System.Drawing.Point(15, 329);
            this.txtcpfAluno.Mask = "000.000.000-00";
            this.txtcpfAluno.Name = "txtcpfAluno";
            this.txtcpfAluno.Size = new System.Drawing.Size(100, 20);
            this.txtcpfAluno.TabIndex = 15;
            // 
            // txttelefoneResponsavel
            // 
            this.txttelefoneResponsavel.Location = new System.Drawing.Point(386, 328);
            this.txttelefoneResponsavel.Mask = "(00)00000-0000";
            this.txttelefoneResponsavel.Name = "txttelefoneResponsavel";
            this.txttelefoneResponsavel.Size = new System.Drawing.Size(95, 20);
            this.txttelefoneResponsavel.TabIndex = 16;
            // 
            // cadastrarAluno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Indigo;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txttelefoneResponsavel);
            this.Controls.Add(this.txtcpfAluno);
            this.Controls.Add(this.txtdataNascimentoAluno);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtnomeResponsavel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.txtemailaluno);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblnomeAluno);
            this.Controls.Add(this.btncasdastrarAluno);
            this.Controls.Add(this.txtnomeAluno);
            this.Controls.Add(this.label1);
            this.Name = "cadastrarAluno";
            this.Text = "Cadastrar Aluno";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtnomeAluno;
        private System.Windows.Forms.Button btncasdastrarAluno;
        private System.Windows.Forms.Label lblnomeAluno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtemailaluno;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MaskedTextBox txtdataNascimentoAluno;
        private System.Windows.Forms.MaskedTextBox txtcpfAluno;
        private System.Windows.Forms.MaskedTextBox txttelefoneResponsavel;
        private System.Windows.Forms.TextBox txtnomeResponsavel;
    }
}