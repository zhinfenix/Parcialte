
    namespace Parcialte.Models
    {
        public class Respuesta
        {
            public int Id { get; set; }
         public string Contenido { get; set; } = string.Empty;
          public int PreguntaId { get; set; } 
           
       public DateTime FechaCreacion { get; set; } = DateTime.Now;
        }
    }

 