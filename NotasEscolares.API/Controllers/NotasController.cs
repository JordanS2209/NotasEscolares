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
    public class NotasController : ControllerBase
    {
        private readonly DbbContext _context;

        public NotasController(DbbContext context)
        {
            _context = context;
        }

        // GET: api/Notas
        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Nota>>>> GetNota()
        {
            try
            {
                var data = await _context.Notas.ToListAsync();
                return ApiResult<List<Nota>>.Ok(data);
            }
            catch (Exception ex)
            {
                return ApiResult<List<Nota>>.Fail(ex.Message);
            }
        }

        // GET: api/Notas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Nota>>> GetNota(int id)
        {
            try
            {
                var nota = await _context.Notas
                    .Include(n => n.Bimestre)
                    .Include(n => n.Asignatura)
                    .Include(n => n.Estudiante)
                    .FirstOrDefaultAsync(n => n.Id == id);

                if (nota == null)
                {
                    return ApiResult<Nota>.Fail("Datos no encontrados");
                }

                return ApiResult<Nota>.Ok(nota);
            }
            catch (Exception ex)
            {
                return ApiResult<Nota>.Fail(ex.Message);
            }
        }

        // PUT: api/Notas/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<Nota>>> PutNota(int id, Nota nota)
        {
            if (id != nota.Id)
            {
                return ApiResult<Nota>.Fail("No coinciden los identificadores");
            }

            _context.Entry(nota).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!NotaExists(id))
                {
                    return ApiResult<Nota>.Fail("Datos no encontrados");
                }
                else
                {
                    return ApiResult<Nota>.Fail(ex.Message);
                }
            }

            return ApiResult<Nota>.Ok(null);
        }

        // POST: api/Notas
        [HttpPost]
        public async Task<ActionResult<ApiResult<Nota>>> PostNota(Nota nota)
        {
            try
            {
                _context.Notas.Add(nota);
                await _context.SaveChangesAsync();

                return ApiResult<Nota>.Ok(nota);
            }
            catch (Exception ex)
            {
                return ApiResult<Nota>.Fail(ex.Message);
            }
        }

        // DELETE: api/Notas/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<Nota>>> DeleteNota(int id)
        {
            try
            {
                var nota = await _context.Notas.FindAsync(id);
                if (nota == null)
                {
                    return ApiResult<Nota>.Fail("Datos no encontrados");
                }

                _context.Notas.Remove(nota);
                await _context.SaveChangesAsync();

                return ApiResult<Nota>.Ok(null);
            }
            catch (Exception ex)
            {
                return ApiResult<Nota>.Fail(ex.Message);
            }
        }

        private bool NotaExists(int id)
        {
            return _context.Notas.Any(e => e.Id == id);
        }
    }
}
