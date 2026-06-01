
namespace Capa.Aplicacion.Servicios;

using Capa.Dominio.Interfaces;



public class ServicioCuenta
{
    private readonly IRepositorioCuentas _repositorioCuentas;

    // Inyección de dependencia del repositorio
    public ServicioCuenta(IRepositorioCuentas repositorioCuentas)
    {
        _repositorioCuentas = repositorioCuentas;
    }

    // Método para crear una nueva cuenta
    public void CrearNuevaCuenta(string nombre)
    {
        // Validación simple (puedes agregar más validaciones según tus necesidades)
        if (nombre == null || nombre.Trim() == "")
        {
            throw new ArgumentException("El nombre de la cuenta no puede estar vacío.");
        }

        // Crear una nueva cuenta utilizando el mapper
        var nuevaCuenta = Mapeos.CuentaMapper.MapToEntity(new DTOs.CrearCuentaInput { Nombre = nombre });

        // Agregar la nueva cuenta al repositorio
        _repositorioCuentas.Agregar(nuevaCuenta);

    }


}