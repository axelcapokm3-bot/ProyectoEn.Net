
namespace Capa.Dominio.Entidades;

public class Cuenta
{
    // Propiedades automáticas: más limpias y fáciles de leer
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public float Saldo { get; private set; }

    public Cuenta(int id, string nombre, float saldoInicial)
    {
        Id = id;

        // Corrección de lógica: Validar que el nombre no sea nulo ni esté vacío
        if (nombre == null || nombre.Trim() == "")
        {
            throw new ArgumentException("El nombre no puede estar vacío.");
        }
        Nombre = nombre;

        // El saldo inicial no puede ser negativo
        if (saldoInicial < 0)
        {
            throw new ArgumentException("El saldo no puede ser negativo.");
        }
        Saldo = saldoInicial;
    }

    // public void Depositar(float cantidad)
    // {
    //     if (cantidad > 0)
    //     {
    //         // SUMAR al saldo, no reemplazarlo
    //         Saldo += cantidad;
    //     }
    //     else
    //     {
    //         throw new ArgumentException("La cantidad debe ser mayor a cero.");
    //     }
    // }

    // public void Extraer(float monto)
    // {
    //     if (monto <= 0)
    //     {
    //         throw new ArgumentException("El monto debe ser mayor a cero.");
    //     }

    //     if (monto > Saldo)
    //     {
    //         throw new InvalidOperationException("Saldo insuficiente.");
    //     }

    //     // RESTAR del saldo actual
    //     Saldo -= monto;
    // }
}