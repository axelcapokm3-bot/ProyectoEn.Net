namespace PruebaCompilador.Capa.Presentacion.CuentaController;

using Microsoft.AspNetCore.Mvc;
using Capa.Aplicacion.Servicios;

namespace Capa.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentaController : ControllerBase
    {
        private readonly ServicioCuenta _servicioCuenta;

        // Inyección de dependencia de tu Capa de Aplicación
        public CuentaController(ServicioCuenta servicioCuenta)
        {
            _servicioCuenta = servicioCuenta;
        }

        [HttpPost]
        public IActionResult Crear([FromBody] string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                return BadRequest("El nombre es requerido");
            }

            // Llamada al servicio de la lógica de negocio
            _servicioCuenta.CrearNuevaCuenta(nombre);

            return Ok(new { mensaje = "Cuenta creada exitosamente", usuario = nombre });
        }
    }
}
