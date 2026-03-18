using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aplicativoEscola
{
    public class Aluno
    {

       public string nomeAluno { get; set; }
        
        public string dataNascimentoAluno { get; set; }

        public string nomeResponsavel { get; set; }

        public string datanascimentoResponsavel { get; set; }

        public string turmas {  get; set; }

        public int _idaluno { get; set; }

        public string _telefoneResponsavel { get; set; }

        public string _cpfResponsavel { get; set; }

        public Aluno(string nomeAluno, string dataNascimentoAluno, string nomeResponsavel, string datanascimentoResponsavel, string turmas, string idaluno, string telefoneResponsavel, string cpfResponsavel)
        {
            nomeAluno = nomeAluno;
            dataNascimentoAluno = dataNascimentoAluno;
            nomeResponsavel = nomeResponsavel;
            datanascimentoResponsavel = datanascimentoResponsavel;
            turmas = turmas;
            _idaluno = _idaluno;
            _telefoneResponsavel = telefoneResponsavel;
            _cpfResponsavel = cpfResponsavel;
        }
    }

}
