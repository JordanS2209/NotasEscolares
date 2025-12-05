using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotasEscolares.Modelos;

namespace NotasEscolares.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudiantesController : ControllerBase
    {
        private readonly DbbContext _context;

        public EstudiantesController(DbbContext context)
        {
            _context = context;
        }

        // GET: api/Estudiantes
        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Estudiante>>>> GetEstudiante()
        {
            try
            {
                var data = await _context.Estudiantes.ToListAsync();
                return ApiResult<List<Estudiante>>.Ok(data);
            }
            catch (Exception ex)
            {
                return ApiResult<List<Estudiante>>.Fail(ex.Message);
            }
        }

        // GET: api/Estudiantes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Estudiante>>> GetEstudiante(int id)
        {
            try
            {
                var estudiante = await _context.Estudiantes
                    .Include(e => e.Asignaturas)
                    .Include(e => e.Profesores)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (estudiante == null)
                {
                    return ApiResult<Estudiante>.Fail("Datos no encontrados");
                }

                return ApiResult<Estudiante>.Ok(estudiante);
            }
            catch (Exception ex)
            {
                return ApiResult<Estudiante>.Fail(ex.Message);
            }
        }

        // PUT: api/Estudiantes/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<Estudiante>>> PutEstudiante(int id, Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return ApiResult<Estudiante>.Fail("No coinciden los identificadores");
            }

            _context.Entry(estudiante).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!EstudianteExists(id))
                {
                    return ApiResult<Estudiante>.Fail("Datos no encontrados");
                }
                else
                {
                    return ApiResult<Estudiante>.Fail(ex.Message);
                }
            }

            return ApiResult<Estudiante>.Ok(null);
        }

        // POST: api/Estudiantes
        [HttpPost]
        public async Task<ActionResult<ApiResult<Estudiante>>> PostEstudiante(Estudiante estudiante)
        {
            try
            {
                _context.Estudiantes.Add(estudiante);
                await _context.SaveChangesAsync();

                return ApiResult<Estudiante>.Ok(estudiante);
            }
            catch (Exception ex)
            {
                return ApiResult<Estudiante>.Fail(ex.Message);
            }
        }

        // DELETE: api/Estudiantes/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<Estudiante>>> DeleteEstudiante(int id)
        {
            try
            {
                var estudiante = await _context.Estudiantes.FindAsync(id);
                if (estudiante == null)
                {
                    return ApiResult<Estudiante>.Fail("Datos no encontrados");
                }

                _context.Estudiantes.Remove(estudiante);
                await _context.SaveChangesAsync();

                return ApiResult<Estudiante>.Ok(null);
            }
            catch (Exception ex)
            {
                return ApiResult<Estudiante>.Fail(ex.Message);
            }
        }

        private bool EstudianteExists(int id)
        {
            return _context.Estudiantes.Any(e => e.Id == id);
        }
    }
}
