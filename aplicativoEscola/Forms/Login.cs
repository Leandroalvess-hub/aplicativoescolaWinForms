using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace aplicativoEscola
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Conexao conexao = new Conexao();

            try
            {
                conexao.AbrirConexao();

                string sql = "SELECT * FROM usuarios WHERE Usuario = Usuario AND Senha = @senha";

                MySqlCommand comando = new MySqlCommand(sql, conexao.conexao);

                comando.Parameters.AddWithValue("@Usuario", txtUsuarioLogin.Text);
                comando.Parameters.AddWithValue("@senha", txtSenhaLogin.Text);

                MySqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    MessageBox.Show("Login realizado com sucesso!");
                    SessaoSistema.idUsuario = reader["CPF"].ToString();
                    SessaoSistema.nomeUsuario = reader["nome"].ToString();
                    reader.Close();
                    conexao.FecharConexao();
                    this.Hide();
                    frmMenuPrincipal menuPrincipal = new frmMenuPrincipal();
                    menuPrincipal.ShowDialog();
                    this.Dispose();

                }
                else
                {
                    MessageBox.Show("Usuario ou senha incorretos. Tente novamente. ");
                    conexao.FecharConexao();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao realizar Login. Erro: " + ex.Message);
                conexao.FecharConexao();
            }
        }




        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click_1(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click_1(object sender, EventArgs e)
        {
            frmCadastro telaCadastro = new frmCadastro();
            telaCadastro.ShowDialog();
        }
    }
}
