using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NotasEscolares.Modelos;

    public class DbbContext : DbContext
    {
        public DbbContext (DbContextOptions<DbbContext> options)
            : base(options)
        {
        }

        public DbSet<NotasEscolares.Modelos.Asignatura> Asignaturas { get; set; } = default!;

        public DbSet<NotasEscolares.Modelos.Bimestre> Bimestres { get; set; } = default!;

        public DbSet<NotasEscolares.Modelos.Estudiante> Estudiantes { get; set; } = default!;

        public DbSet<NotasEscolares.Modelos.Nota> Notas { get; set; } = default!;

        public DbSet<NotasEscolares.Modelos.Profesor> Profesores { get; set; } = default!;
    }
