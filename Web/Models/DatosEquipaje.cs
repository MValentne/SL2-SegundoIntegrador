using System.ComponentModel.DataAnnotations;

namespace CheckInWeb.Models;

// Lo que completa el usuario para agregar o actualizar un equipaje (se envía tal cual a la API).
public class DatosEquipaje
{
    [Required(ErrorMessage = "El peso es obligatorio.")]
    [Range(0.01, 9999, ErrorMessage = "El peso debe ser mayor a cero.")]
    public double? Peso { get; set; }

    public static DatosEquipaje Desde(Equipaje equipaje) => new()
    {
        Peso = equipaje.PesoKg
    };
}
