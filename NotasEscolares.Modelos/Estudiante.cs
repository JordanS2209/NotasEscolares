using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotasEscolares.Modelos
{
    public class Estudiante
    {
        public int Id { get; set; }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public long Cedula { get; set; }
        public List<Asignatura>? Asignaturas { get; set; }
        public Profesor? Profesores { get; set; }
    }
}
