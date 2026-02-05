using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Estoque
    {
        public int Id { get; set; }
        public int LivroId { get; set; }
        public int Quantidade { get; set; }
        public bool Disponivel { get; set; }


        public Estoque() 
        {
            Id = 0;
            LivroId = 0;
            Quantidade = 0;
            Disponivel = false;
        }
    }
}
