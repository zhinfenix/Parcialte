
    namespace Parcialte.Models
    {
        public class Pregunta
        {
         public int Id { get; set; }
          public string Enunciado { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
             public string Estado { get; set; } = "Sin resolver";
          public List<Respuesta> Respuestas { get; set; } = new();
        }
    }
