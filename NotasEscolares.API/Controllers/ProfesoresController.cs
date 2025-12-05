using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotasEscolares.Modelos;

namespace NotasEscolares.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesoresController : ControllerBase
    {
        private readonly DbbContext _context;

        public ProfesoresController(DbbContext context)
        {
            _context = context;
        }

        // GET: api/Profesores
        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Profesor>>>> GetProfesor()
        {
            try
            {
                var data = await _context.Profesores.ToListAsync();
                return ApiResult<List<Profesor>>.Ok(data);
            }
            catch (Exception ex)
            {
                return ApiResult<List<Profesor>>.Fail(ex.Message);
            }
        }

        // GET: api/Profesores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Profesor>>> GetProfesor(int id)
        {
            try
            {
                var profesor = await _context.Profesores
                    .Include(p => p.Asignaturas)
                    .Include(p => p.Estudiantes)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (profesor == null)
                {
                    return ApiResult<Profesor>.Fail("Datos no encontrados");
                }

                return ApiResult<Profesor>.Ok(profesor);
            }
            catch (Exception ex)
            {
                return ApiResult<Profesor>.Fail(ex.Message);
            }
        }

        // PUT: api/Profesores/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<Profesor>>> PutProfesor(int id, Profesor profesor)
        {
            if (id != profesor.Id)
            {
                return ApiResult<Profesor>.Fail("No coinciden los identificadores");
            }

            _context.Entry(profesor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!ProfesorExists(id))
                {
                    return ApiResult<Profesor>.Fail("Datos no encontrados");
                }
                else
                {
                    return ApiResult<Profesor>.Fail(ex.Message);
                }
            }

            return ApiResult<Profesor>.Ok(null);
        }

        // POST: api/Profesores
        [HttpPost]
        public async Task<ActionResult<ApiResult<Profesor>>> PostProfesor(Profesor profesor)
        {
            try
            {
                _context.Profesores.Add(profesor);
                await _context.SaveChangesAsync();

                return ApiResult<Profesor>.Ok(profesor);
            }
            catch (Exception ex)
            {
                return ApiResult<Profesor>.Fail(ex.Message);
            }
        }

        // DELETE: api/Profesores/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<Profesor>>> DeleteProfesor(int id)
        {
            try
            {
                var profesor = await _context.Profesores.FindAsync(id);
                if (profesor == null)
                {
                    return ApiResult<Profesor>.Fail("Datos no encontrados");
                }

                _context.Profesores.Remove(profesor);
                await _context.SaveChangesAsync();

                return ApiResult<Profesor>.Ok(null);
            }
            catch (Exception ex)
            {
                return ApiResult<Profesor>.Fail(ex.Message);
            }
        }

        private bool ProfesorExists(int id)
        {
            return _context.Profesores.Any(e => e.Id == id);
        }
    }
}
