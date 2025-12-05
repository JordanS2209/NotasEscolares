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
    public class BimestresController : ControllerBase
    {
        private readonly DbbContext _context;

        public BimestresController(DbbContext context)
        {
            _context = context;
        }

        // GET: api/Bimestres
        [HttpGet]
        public async Task<ActionResult<ApiResult<List<Bimestre>>>> GetBimestre()
        {
            try
            {
                var data = await _context.Bimestres.ToListAsync();
                return ApiResult<List<Bimestre>>.Ok(data);
            }
            catch (Exception ex)
            {
                return ApiResult<List<Bimestre>>.Fail(ex.Message);
            }
        }

        // GET: api/Bimestres/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResult<Bimestre>>> GetBimestre(int id)
        {
            try
            {
                var bimestre = await _context.Bimestres
                    .Include(b => b.Asignaturas)
                    .Include(b => b.Estudiantes)
                    .Include(b => b.Notas)
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (bimestre == null)
                {
                    return ApiResult<Bimestre>.Fail("Datos no encontrados");
                }

                return ApiResult<Bimestre>.Ok(bimestre);
            }
            catch (Exception ex)
            {
                return ApiResult<Bimestre>.Fail(ex.Message);
            }
        }

        // PUT: api/Bimestres/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResult<Bimestre>>> PutBimestre(int id, Bimestre bimestre)
        {
            if (id != bimestre.Id)
            {
                return ApiResult<Bimestre>.Fail("No coinciden los identificadores");
            }

            _context.Entry(bimestre).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!BimestreExists(id))
                {
                    return ApiResult<Bimestre>.Fail("Datos no encontrados");
                }
                else
                {
                    return ApiResult<Bimestre>.Fail(ex.Message);
                }
            }

            return ApiResult<Bimestre>.Ok(null);
        }

        // POST: api/Bimestres
        [HttpPost]
        public async Task<ActionResult<ApiResult<Bimestre>>> PostBimestre(Bimestre bimestre)
        {
            try
            {
                _context.Bimestres.Add(bimestre);
                await _context.SaveChangesAsync();

                return ApiResult<Bimestre>.Ok(bimestre);
            }
            catch (Exception ex)
            {
                return ApiResult<Bimestre>.Fail(ex.Message);
            }
        }

        // DELETE: api/Bimestres/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResult<Bimestre>>> DeleteBimestre(int id)
        {
            try
            {
                var bimestre = await _context.Bimestres.FindAsync(id);
                if (bimestre == null)
                {
                    return ApiResult<Bimestre>.Fail("Datos no encontrados");
                }

                _context.Bimestres.Remove(bimestre);
                await _context.SaveChangesAsync();

                return ApiResult<Bimestre>.Ok(null);
            }
            catch (Exception ex)
            {
                return ApiResult<Bimestre>.Fail(ex.Message);
            }
        }

        private bool BimestreExists(int id)
        {
            return _context.Bimestres.Any(e => e.Id == id);
        }
    }
}
