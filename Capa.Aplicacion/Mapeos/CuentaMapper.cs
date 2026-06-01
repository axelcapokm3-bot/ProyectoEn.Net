namespace Capa.Aplicacion.Mapeos;

using Capa.Aplicacion.DTOs;
using Capa.Dominio.Entidades;

public class CuentaMapper // Clase normal (se puede hacer 'new CuentaMapper()')
{
    public static Cuenta MapToEntity(CrearCuentaInput input) // Método estático
    {
        return new Cuenta(
            id: 0,
            nombre: input.Nombre,
            saldoInicial: 0
        );
    }
}