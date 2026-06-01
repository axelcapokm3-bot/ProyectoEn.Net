using Capa.Dominio.Entidades;
using Capa.Dominio.Interfaces;

namespace Capa.Infraestructura.Repositorios;

public class RepositorioCuentas : IRepositorioCuentas
{
    private readonly List<Cuenta> _cuentas = new List<Cuenta>();

    public void Agregar(Cuenta cuenta)
    {
        _cuentas.Add(cuenta);
    }

    public Cuenta? ObtenerPorId(int id)
    {
        for (int i = 0; i < _cuentas.Count; i++)
        {
            if (_cuentas[i].Id == id)
            {
                return _cuentas[i];
            }
        }
        return null; // Retorna null si no se encuentra la cuenta   
    }

    public void Eliminar(int id)
    {
        for (int i = 0; i < _cuentas.Count; i++)
        {
            if (_cuentas[i].Id == id)
            {
                _cuentas.RemoveAt(i);
                return; // Salir después de eliminar la cuenta
            }
        }
    }


    public void Actualizar(Cuenta cuenta)
    {
        for (int i = 0; i < _cuentas.Count; i++)
        {
            if (_cuentas[i].Id == cuenta.Id)
            {
                _cuentas[i] = cuenta; // Reemplaza la cuenta existente con la nueva
                return; // Salir después de actualizar la cuenta
            }
        }
    }


}
