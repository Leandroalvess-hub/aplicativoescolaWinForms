using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aplicativoEscola
{
    public partial class frmCadastro : Form
    {

        public string Nome;
        public string dataNascimento;
        protected string Estado;
        protected string Cidade;
        private string Usuario;
        private string CPF;
        private string Telefone;
        private string Senha;


        public frmCadastro()
        {
            InitializeComponent();
        }

        private void frmCadastro_Load(object sender, EventArgs e)
        {
            
        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            
           

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCidade_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Nome = txtNome.Text;
            dataNascimento = txtdataNascimento.Text;
            Telefone = txtTelefone.Text;
            Cidade = txtCidade.Text;
            CPF = txtCPF.Text;
            Senha = txtSenha.Text;
            Estado = txtEstado.Text;
            Usuario = txtUsuario.Text;


            Professor professorObjeto = new Professor(Nome, dataNascimento, Estado, Cidade, CPF, Telefone, Usuario, Senha);
            professorObjeto.CadastrarProfessor();
            this.Close();

        }
    }
}
