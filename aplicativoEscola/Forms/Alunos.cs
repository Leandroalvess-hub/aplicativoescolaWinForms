
using System;
using System.Windows.Forms;

namespace aplicativoEscola.Forms
{
    public partial class Alunos : Form
    {

        string nomeAluno, dataNascimentoAluno, nomeResponsavel,
               dataNascimentoResponsavel, telefoneResponsavel, cpfResponsavel;

        int idAluno;
        private string datanascimentoResponsavel;
        private string turmas;
        private string _idaluno;

        public Alunos()
        {
            InitializeComponent();
        }

        private void Alunos_Load(object sender, EventArgs e)
        {
            ListarAlunos();
        }

        private void txtbuscaAluno_TextChanged(object sender, EventArgs e)
        {

        }

        private void grdBusca_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            nomeAluno = grdBusca.CurrentRow.Cells[0].Value.ToString();
            dataNascimentoAluno = grdBusca.CurrentRow.Cells[1].Value.ToString();
            nomeResponsavel = grdBusca.CurrentRow.Cells[2].Value.ToString();
            dataNascimentoResponsavel = grdBusca.CurrentRow.Cells[3].Value.ToString();
            telefoneResponsavel = grdBusca.CurrentRow.Cells[4].Value.ToString();
            cpfResponsavel = grdBusca.CurrentRow.Cells[5].Value.ToString();
            idAluno = int.Parse(grdBusca.CurrentRow.Cells[6].Value.ToString());
        }

       


        private void btneditarAluno_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(nomeAluno))
            {
                MessageBox.Show("Selecione um aluno primeiro.");
                return;
            }

            Aluno alunoSelecionado = new Aluno(nomeAluno, dataNascimentoAluno, nomeResponsavel, datanascimentoResponsavel, turmas, _idaluno, telefoneResponsavel, cpfResponsavel

            );

           

            frmalterarAluno frm = new frmalterarAluno(alunoSelecionado);
            frm.ShowDialog();
            frm.Dispose();

            ListarAlunos();
        }

     
       
  
        private void btnbuscarAluno_Click(object sender, EventArgs e)
        {
            ListarAlunos();
        }

      

        private void ListarAlunos()
        {
          
        }

   

        private void btnexcluirAluno_Click(object sender, EventArgs e)
        {
            if (idAluno <= 0)
            {
                MessageBox.Show("Selecione um aluno antes de excluir.");
                return;
            }

            var resposta = MessageBox.Show(
                "Deseja realmente excluir?",
                "Atenção",
                MessageBoxButtons.YesNo
            );

            if (resposta == DialogResult.Yes)
            {
               

                ListarAlunos();
            }
        }
    }
}
