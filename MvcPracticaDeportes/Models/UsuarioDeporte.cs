namespace MvcPracticaDeportes.Models
{
    public class UsuarioDeporte
    {
        public int IdUsuario { get; set; }
        public int IdCurso { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Imagen { get; set; }
        public string NombreActividad { get; set; }
        public DateTime FechaInscripcion { get; set; }
        public string NombreCurso { get; set; }
        public bool QuiereSerCapitan { get; set; }

    }
}
