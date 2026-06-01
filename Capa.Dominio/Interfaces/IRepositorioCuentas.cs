using Capa.Dominio.Entidades;

namespace Capa.Dominio.Interfaces;

using Capa.Dominio.Entidades;
public interface IRepositorioCuentas
{
  // Agrega una nueva cuenta al sistema
  public void Agregar(Cuenta cuenta);

  // Busca una cuenta específica por su ID
  public Cuenta? ObtenerPorId(int id);

  public void Eliminar(int id);

  public void Actualizar(Cuenta cuenta);

  public List<Cuenta> ObtenerTodas();









}