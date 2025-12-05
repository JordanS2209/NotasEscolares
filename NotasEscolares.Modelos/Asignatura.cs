using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotasEscolares.Modelos
{
    public class Asignatura
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int ProfesorId { get; set; }
        public Profesor? Profesor { get; set; }
        public List<Nota>? Notas { get; set; }




    }
}
