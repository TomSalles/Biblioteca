using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Emprestimo
    {
        public int Id { get; set; }
        public int LivroId { get; set; }
        public DateTime dtInicio { get; set; }
        public DateTime dtFim { get; set; }

        public Emprestimo() 
        {
            Id = 0;
            LivroId = 0;
            dtInicio = DateTime.Now;
            dtFim = DateTime.Now;
        }
    }
}
