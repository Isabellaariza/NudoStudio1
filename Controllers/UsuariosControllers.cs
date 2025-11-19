using Microsoft.AspNetCore.Mvc;
using ApiNudoStudio.Models;
using ApiNudoStudio.Data;

namespace ApiNudoStudio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly NudoStudioContext _context;

        public UsuariosController(NudoStudioContext context)
        {
            _context = context;
        }

        //GET: api/usuarios
        [HttpGet]
        public ActionResult GetUsuarios()
        {
            var usuarios = _context.Usuarios.ToList();
            return Ok(usuarios);
        }

        //GET: api/usuarios/5
        [HttpGet("{id}")]
        public ActionResult GetUsuarios(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        //POST: api/usuarios
        [HttpPost]
        public ActionResult CrearUsuario(Usuario nuevo)
        {
            _context.Usuarios.Add(nuevo);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetUsuarios), new { id = nuevo.Id }, nuevo);
        }

        //PUT: api/usuarios/5
        [HttpPut("{id}")]
        public ActionResult ActualizarUsuario(int id, Usuario actualizado)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null) return NotFound();

            usuario.Documento = actualizado.Documento;
            usuario.Nombre = actualizado.Nombre;
            usuario.Correo = actualizado.Correo;
            usuario.Direccion = actualizado.Direccion;
            usuario.Telefono = actualizado.Telefono;
            usuario.Fecha_Registro = actualizado.Fecha_Registro;
            usuario.Rol = actualizado.Rol;
            usuario.Estado = actualizado.Estado;
            _context.SaveChanges();
            return Ok(usuario);
        }

        //DELETE: api/usuarios/5
        [HttpDelete("{id}")]
        public ActionResult EliminarUsuario(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null) return NotFound();

            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();
            return NoContent();
        }
    }
}