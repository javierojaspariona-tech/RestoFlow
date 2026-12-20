using System.ComponentModel.DataAnnotations;
namespace BiteFlow.Web.Models;

public class UsuarioViewModel
{
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "Ingresa los nombres."), StringLength(100, ErrorMessage = "Los nombres admiten máximo 100 caracteres.")]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "Ingresa los apellidos."), StringLength(100, ErrorMessage = "Los apellidos admiten máximo 100 caracteres.")]
    public string Apellidos { get; set; } = "";

    [Required(ErrorMessage = "Ingresa el correo."),
     EmailAddress(ErrorMessage = "Ingresa un correo válido."),
     StringLength(254, ErrorMessage = "El correo admite máximo 254 caracteres."),
     Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = "";

    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres."),
     DataType(DataType.Password), Display(Name = "Contraseña")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Selecciona un rol.")]
    public string Rol { get; set; } = Roles.Cajero;
}
