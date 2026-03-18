namespace aplicativoEscola.Forms
{
    partial class Alunos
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
            this.btnexcluirAluno = new System.Windows.Forms.Button();
            this.btneditarAluno = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbuscaAluno = new System.Windows.Forms.TextBox();
            this.grdBusca = new System.Windows.Forms.DataGridView();
            this.btnbuscarAluno = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grdBusca)).BeginInit();
            this.SuspendLayout();
            // 
            // btnexcluirAluno
            // 
            this.btnexcluirAluno.Location = new System.Drawing.Point(662, 140);
            this.btnexcluirAluno.Name = "btnexcluirAluno";
            this.btnexcluirAluno.Size = new System.Drawing.Size(75, 23);
            this.btnexcluirAluno.TabIndex = 2;
            this.btnexcluirAluno.Text = "Excluir";
            this.btnexcluirAluno.UseVisualStyleBackColor = true;
            this.btnexcluirAluno.Click += new System.EventHandler(this.btnexcluirAluno_Click);
            // 
            // btneditarAluno
            // 
            this.btneditarAluno.Location = new System.Drawing.Point(517, 141);
            this.btneditarAluno.Name = "btneditarAluno";
            this.btneditarAluno.Size = new System.Drawing.Size(75, 23);
            this.btneditarAluno.TabIndex = 3;
            this.btneditarAluno.Text = "Editar";
            this.btneditarAluno.UseVisualStyleBackColor = true;
            this.btneditarAluno.Click += new System.EventHandler(this.btneditarAluno_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(239, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(318, 46);
            this.label1.TabIndex = 4;
            this.label1.Text = "Central do Aluno";
            // 
            // txtbuscaAluno
            // 
            this.txtbuscaAluno.Location = new System.Drawing.Point(36, 143);
            this.txtbuscaAluno.Name = "txtbuscaAluno";
            this.txtbuscaAluno.Size = new System.Drawing.Size(266, 20);
            this.txtbuscaAluno.TabIndex = 5;
            this.txtbuscaAluno.Text = "Pesquisar..";
            this.txtbuscaAluno.TextChanged += new System.EventHandler(this.txtbuscaAluno_TextChanged);
            // 
            // grdBusca
            // 
            this.grdBusca.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdBusca.GridColor = System.Drawing.SystemColors.Control;
            this.grdBusca.Location = new System.Drawing.Point(23, 183);
            this.grdBusca.Name = "grdBusca";
            this.grdBusca.Size = new System.Drawing.Size(752, 211);
            this.grdBusca.TabIndex = 6;
            this.grdBusca.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdBusca_CellContentClick);
            // 
            // btnbuscarAluno
            // 
            this.btnbuscarAluno.Location = new System.Drawing.Point(383, 140);
            this.btnbuscarAluno.Name = "btnbuscarAluno";
            this.btnbuscarAluno.Size = new System.Drawing.Size(75, 23);
            this.btnbuscarAluno.TabIndex = 7;
            this.btnbuscarAluno.Text = "Buscar";
            this.btnbuscarAluno.UseVisualStyleBackColor = true;
            this.btnbuscarAluno.Click += new System.EventHandler(this.btnbuscarAluno_Click);
            // 
            // Alunos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Indigo;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnbuscarAluno);
            this.Controls.Add(this.grdBusca);
            this.Controls.Add(this.txtbuscaAluno);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btneditarAluno);
            this.Controls.Add(this.btnexcluirAluno);
            this.Name = "Alunos";
            this.Text = "Alunos";
            this.Load += new System.EventHandler(this.Alunos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdBusca)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnexcluirAluno;
        private System.Windows.Forms.Button btneditarAluno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbuscaAluno;
        private System.Windows.Forms.DataGridView grdBusca;
        private System.Windows.Forms.Button btnbuscarAluno;
    }
}