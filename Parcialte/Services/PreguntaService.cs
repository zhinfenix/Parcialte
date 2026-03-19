using Parcialte.Interfaces;
using Parcialte.Models;

namespace Parcialte.Services
{
    public class PreguntaService : IPreguntaService
    {
        private readonly IPregunta _dao;
       
    public PreguntaService(IPregunta dao)
        {
            _dao = dao;
      }

    public async Task CreateAnswer(Respuesta respuesta)
     {
            
      await _dao.SaveAnswer(respuesta);
         
           
     await SetStatusToResolved(respuesta.PreguntaId);
      }

        private async Task SetStatusToResolved(int id)
        {
            var pregunta = await _dao.GetById(id);
            if (pregunta != null)
            {
                pregunta.Estado = "Resuelta";
                await _dao.Update(pregunta);
            }
        }
    }
}