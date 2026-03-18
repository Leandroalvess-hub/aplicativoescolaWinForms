using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace aplicativoEscola
{
    public class Professor
    {
        public string Nome { get; set; }
        public string dataNascimento { get; set; }
        protected string Estado { get; set; }
        protected string Cidade { get; set; }
        private string Usuario { get; set; }

        private string Senha { get; set; }
        private string CPF { get; set; }
        private string Telefone { get; set; }



        public Professor(string nomeConst, string dataNascimentoConst, string EstadoConst, string CidadeConst, string CPFConst, string TelefoneConst, string UsuarioConst, string SenhaConst)
        {        
            Nome = nomeConst;
            dataNascimento = dataNascimentoConst;
            Estado = EstadoConst;  
            Cidade = CidadeConst;
            CPF = CPFConst;
            Telefone = TelefoneConst;
            Usuario = UsuarioConst;
            Senha = SenhaConst;

        }

       

        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;
        frmCadastro telaCadastro = new frmCadastro();





        public void CadastrarProfessor()
        {
            try
            {
                conexao.AbrirConexao();

                sql = "INSERT INTO professor (Nome, dataNascimento, Telefone, CPF, Estado, Cidade, Usuario, Senha) VALUES (@Nome, @dataNascimento, @Telefone, @CPF, @Estado, @Cidade, @Usuario, @Senha)";

                comando = new MySqlCommand(sql, conexao.conexao);

                comando.Parameters.AddWithValue("@Nome", Nome);
                comando.Parameters.AddWithValue("@dataNascimento", dataNascimento);
                comando.Parameters.AddWithValue("@Telefone", Telefone);
                comando.Parameters.AddWithValue("@CPF", CPF);
                comando.Parameters.AddWithValue("@Estado", Estado);
                comando.Parameters.AddWithValue("@Cidade", Cidade);
                comando.Parameters.AddWithValue("@Usuario", Usuario);
                comando.Parameters.AddWithValue("@Senha", Senha);

                comando.ExecuteNonQuery();

                MessageBox.Show("Professor cadastrado com sucesso!");

                conexao.FecharConexao();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar professor: " + ex.Message);
            }
        }

    }
}
