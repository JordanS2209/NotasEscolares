namespace NotasEscolares.Modelos
{
    public class Bimestre
    {
        public int Id { get; set; }
        public string BimestreTipo { get; set; }
        public List<Asignatura>? Asignaturas { get; set; }
        public List<Estudiante>? Estudiantes { get; set; }
        public List<Nota>? Notas { get; set; }
    }
}
