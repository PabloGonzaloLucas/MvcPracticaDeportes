using Microsoft.Data.SqlClient;
using MvcPracticaDeportes.Models;
using System.Data;

namespace MvcPracticaDeportes.Repositories
{
    public class RepositoryDeportes
    {
        private DataTable tablaUsuarios;

        public RepositoryDeportes()
        {
            string connectionString = 

            string sql = @"SELECT 
                u.IDUSUARIO,
                u.NOMBRE,
                u.APELLIDOS,
                u.EMAIL,
                u.IMAGEN,
                c.NOMBRE as NombreCurso,
                a.nombre as NombreActividad,
                e.fecha_evento,
                i.quiere_ser_capitan,
                i.fecha_inscripcion
              FROM USUARIOSTAJAMAR u
              INNER JOIN CURSOSTAJAMAR c ON u.IDCURSO = c.IDCURSO
              INNER JOIN INSCRIPCIONES i ON u.IDUSUARIO = i.id_usuario
              INNER JOIN EVENTO_ACTIVIDADES ea ON i.IdEventoActividad = ea.IdEventoActividad
              INNER JOIN ACTIVIDADES a ON ea.IdActividad = a.id_actividad
              INNER JOIN EVENTOS e ON ea.IdEvento = e.id_evento";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaUsuarios = new DataTable();
            ad.Fill(this.tablaUsuarios);
        }

        public List<UsuarioDeporte> GetUsuariosDeportes()
        {
            var consulta = from datos in this.tablaUsuarios.AsEnumerable()
                           select datos;
            List<UsuarioDeporte> usuarios = new List<UsuarioDeporte>();
            foreach(var row in consulta)
            {
                UsuarioDeporte user = new UsuarioDeporte()
                {
                    IdUsuario = row.Field<int>("IDUSUARIO"),
                    Nombre = row.Field<string>("NOMBRE"),
                    Apellido = row.Field<string>("APELLIDOS"),
                    Email = row.Field<string>("EMAIL"),
                    Imagen = row.Field<string>("IMAGEN"),
                    NombreActividad = row.Field<string>("NombreActividad"),
                    FechaInscripcion = row.Field<DateTime>("fecha_inscripcion"),
                    NombreCurso = row.Field<string>("NombreCurso"),
                    QuiereSerCapitan = row.Field<bool>("quiere_ser_capitan")
                };
                usuarios.Add(user);
            }
            return usuarios;
        }

        public UsuarioDeporte FindUsuario(int id)
        {
            var consulta = from datos in this.tablaUsuarios.AsEnumerable()
                           where datos.Field<int>("IDUSUARIO") == id
                           select datos;
            var row = consulta.First();

            UsuarioDeporte user = new UsuarioDeporte()
            {
                IdUsuario = row.Field<int>("IDUSUARIO"),
                Nombre = row.Field<string>("NOMBRE"),
                Apellido = row.Field<string>("APELLIDOS"),
                Email = row.Field<string>("EMAIL"),
                Imagen = row.Field<string>("IMAGEN"),
                NombreActividad = row.Field<string>("NombreActividad"),
                FechaInscripcion = row.Field<DateTime>("fecha_inscripcion"),
                NombreCurso = row.Field<string>("NombreCurso"),
                QuiereSerCapitan = row.Field<bool>("quiere_ser_capitan")
            };

            return user;
        }
    }
}
