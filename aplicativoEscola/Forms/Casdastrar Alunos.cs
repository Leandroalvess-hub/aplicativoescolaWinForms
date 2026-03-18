
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace aplicativoEscola.Forms
{
    public partial class cadastrarAluno : Form
    {
        public cadastrarAluno()
        {
            InitializeComponent();
        }

        private void btncasdastrarAluno_Click(object sender, EventArgs e)
        {

            string conexao = "Server=localhost;Database=EscolaDB;Uid=root;Pwd=;";

            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                try
                {
                    conn.Open();

                    string sql =
                        "INSERT INTO aluno " +
                        "(nomeAluno, dataNascimentoAluno, cpfAluno, emailAluno, nomeResponsavel, telefoneResponsavel) " +
                        "VALUES (@nome, @nasc, @cpf, @email, @responsavel, @telefone)";

                    MySqlCommand comando = new MySqlCommand(sql, conn);

                    // PARAMETROS
                    comando.Parameters.AddWithValue("@nome", txtnomeAluno.Text);
                    comando.Parameters.AddWithValue("@nasc", txtdataNascimentoAluno.Text);
                    comando.Parameters.AddWithValue("@cpf", txtcpfAluno.Text);
                    comando.Parameters.AddWithValue("@email", txtemailaluno.Text);
                    comando.Parameters.AddWithValue("@responsavel", txtnomeResponsavel.Text);
                    comando.Parameters.AddWithValue("@telefone", txttelefoneResponsavel.Text);

                    comando.ExecuteNonQuery();

                    MessageBox.Show("Aluno cadastrado com sucesso!");

                    LimparCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao cadastrar aluno\n\n" + ex.Message);
                }
            }
        }

       
        // LIMPAR CAMPOS APÓS SALVAR
    
        private void LimparCampos()
        {
            txtnomeAluno.Clear();
            txtdataNascimentoAluno.Clear();
            txtcpfAluno.Clear();
            txtemailaluno.Clear();
            txtnomeResponsavel.Clear();
            txttelefoneResponsavel.Clear();

            txtnomeAluno.Focus();
        }
    }
}
