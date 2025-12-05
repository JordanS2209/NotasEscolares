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
    public class AsignaturasController : ControllerBase
    {
        private readonly DbbContext _context;

        public AsignaturasController(DbbContext context)
        {
            _context = context;
        }

        // GET: api/Asignaturas
        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Asignatura>>>> GetAsignatura()
        {
            try
            {
                var data = await _context.Asignaturas.ToListAsync();
                return ApiResult<List<Asignatura>>.Ok(data);
            }
            catch (Exception ex)
            {
                return ApiResult<List<Asignatura>>.Fail(ex.Message);
            }
        }

        // GET: api/Asignaturas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Asignatura>>> GetAsignatura(int id)
        {
            try
            {
                var especie = await _context
                    .Asignaturas
                    .Include(e => e.Profesor)
                    .Include(e => e.Notas)
                    .FirstOrDefaultAsync(e => e.Id== id);

                if (especie == null)
                {
                    return ApiResult<Asignatura>.Fail("Datos no encontrados");
                }

                return ApiResult<Asignatura>.Ok(especie);
            }
            catch (Exception ex)
            {
                return ApiResult<Asignatura>.Fail(ex.Message);
            }
        }

        // PUT: api/Asignaturas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<Asignatura>>> PutAsignatura(int id, Asignatura asignatura)
        {
            if (id != asignatura.Id)
            {
                return ApiResult<Asignatura>.Fail("No coinciden los identificadores");
            }

            _context.Entry(asignatura).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!AsignaturaExists(id))
                {
                    return ApiResult<Asignatura>.Fail("Datos no encontrados");
                }
                else
                {
                    return ApiResult<Asignatura>.Fail(ex.Message);
                }
            }

            return ApiResult<Asignatura>.Ok(null);
        }

        // POST: api/Asignaturas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ApiResult<Asignatura>>> PostAsignatura(Asignatura asignatura)
        {
            try
            {
                _context.Asignaturas.Add(asignatura);
                await _context.SaveChangesAsync();

                return ApiResult<Asignatura>.Ok(asignatura);
            }
            catch (Exception ex)
            {
                return ApiResult<Asignatura>.Fail(ex.Message);
            }
        }

        // DELETE: api/Asignaturas/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<Asignatura>>> DeleteAsignatura(int id)
        {
            try
            {
                var especie = await _context.Asignaturas.FindAsync(id);
                if (especie == null)
                {
                    return ApiResult<Asignatura>.Fail("datos no encontrados");
                }

                _context.Asignaturas.Remove(especie);
                await _context.SaveChangesAsync();

                return ApiResult<Asignatura>.Ok(null);
            }
            catch (Exception ex)
            {
                return ApiResult<Asignatura>.Fail(ex.Message);
            }
        }

        private bool AsignaturaExists(int id)
        {
            return _context.Asignaturas.Any(e => e.Id == id);
        }
    }
}
