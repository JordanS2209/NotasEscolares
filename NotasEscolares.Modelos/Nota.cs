using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotasEscolares.Modelos
{
    public class Nota
    {
        public int Id { get; set; }
        public int BimestreId { get; set; }
        public int AsignaturaId { get; set; }
        public int EstudianteId { get; set; }
        public double Tareas { get; set; } 
        public double Prueba { get; set; }
        public double Examen { get; set; }
        public double NotaFinal { get; set; }
        public double NotaBimestral { get; set; } 
        public Bimestre? Bimestre { get; set; }
        public Asignatura? Asignatura { get; set; }
        public Estudiante? Estudiante { get; set; }

    }
}
