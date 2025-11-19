namespace ApiNudoStudio.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Documento { get; set; } 
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public DateTime? Fecha_Registro { get; set; } 
        public string Rol { get; set; }
        public bool Estado { get; set; }
    }
}