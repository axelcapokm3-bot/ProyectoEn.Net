
using Capa.Dominio.Entidades;
using Capa.Dominio.Interfaces;
namespace Capa.Infraestructura.Persistencia;





public class RepositorioCuentasEnMemoria : IRepositorioCuentas

{
   private List<Cuenta> cuentas = new List<Cuenta>();

      public void Agregar(Cuenta cuenta)
      {
         cuentas.Add(cuenta);
      }
   
      public Cuenta? ObtenerPorId(int id)
      {
         for(int i = 0; i < cuentas.Count; i++)
         {
            if(cuentas[i].Id == id)
            {
               return cuentas[i];
            }
         }
         return null;
      }
}
