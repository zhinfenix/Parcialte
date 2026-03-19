using Parcialte.Models;

namespace Parcialte.Interfaces
{
    public interface IPregunta
    {
        
        Task Create(Pregunta pregunta);
        Task Update(Pregunta pregunta);
        Task <Pregunta?> GetById(int id);
        Task <List<Pregunta>> GetByStatus(string estado);
        Task SaveAnswer(Respuesta respuesta);
    }
}