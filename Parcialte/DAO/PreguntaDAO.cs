using Microsoft.EntityFrameworkCore;
using Parcialte.Data;
using Parcialte.Interfaces;
using Parcialte.Models;

namespace Parcialte.DAO
{
    public class PreguntaDAO : IPregunta
    {
        private readonly ApplicationDbContext _context;

        public PreguntaDAO(ApplicationDbContext context)
      {
           _context = context;
    }

        public async Task Create(Pregunta pregunta)
   {
         _context.Preguntas.Add(pregunta);
          await _context.SaveChangesAsync();
     }

   public async Task Update(Pregunta pregunta)
      {
            _context.Preguntas.Update(pregunta);
            await _context.SaveChangesAsync();
       }

   public async Task<Pregunta?> GetById(int id)
      {
            return await _context.Preguntas.FindAsync(id);
               }
        public async Task<List<Pregunta>> GetByStatus(string estado)
        {

            return await _context.Preguntas
       .Where(p => p.Estado.ToLower() == estado.ToLower())
         .ToListAsync();
        }
 public async Task SaveAnswer(Respuesta respuesta)
     {
         _context.Respuestas.Add(respuesta);
            await _context.SaveChangesAsync();
       }
    }
}


 