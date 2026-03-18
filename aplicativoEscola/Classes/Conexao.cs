using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace aplicativoEscola
{
    public class Conexao
    {
        
            //4 pontos importantes p/ conexao com bd
            string servidor = "localhost";
            string bancoDeDados = "aplicativoescola";
            string usuario = "root";
            string senha = "";
            public MySqlConnection conexao = new MySqlConnection();
        public void AbrirConexao()
        {
            string caminhoConexao = $"server={servidor};database={bancoDeDados};user={usuario};password={senha};";

            conexao = new MySqlConnection(caminhoConexao);
            try
            {
                conexao.Open();
            }
            catch (Exception ex){
                MessageBox.Show("Erro ao abrir conexao. Erro: " + ex.Message);
                
            }
        }

        public void FecharConexao() {
            string caminhoConexao = $"server={servidor};database={bancoDeDados};user={usuario};password={senha};";

            conexao = new MySqlConnection(caminhoConexao);
            try
            {
                conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Fechar conexao. Erro: " + ex.Message);

            }
        }



        
    }
}