using System.ComponentModel.DataAnnotations;
namespace BiteFlow.Web.Models;

public class RegistroClienteViewModel
{
    // Solo letras (con tildes y ñ), espacios, apostrofe y guion. Sin numeros ni simbolos.
    private const string PatronNombre =
        @"^[A-Za-z\u00C1\u00C9\u00CD\u00D3\u00DA\u00DC\u00D1\u00E1\u00E9\u00ED\u00F3\u00FA\u00FC\u00F1]+(?:[ '\-][A-Za-z\u00C1\u00C9\u00CD\u00D3\u00DA\u00DC\u00D1\u00E1\u00E9\u00ED\u00F3\u00FA\u00FC\u00F1]+)*$";

    [Required(ErrorMessage = "Ingresa tus nombres."),
     StringLength(100, ErrorMessage = "Máximo 100 caracteres."),
     RegularExpression(PatronNombre, ErrorMessage = "Los nombres solo pueden tener letras.")]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tus apellidos."),
     StringLength(100, ErrorMessage = "Máximo 100 caracteres."),
     RegularExpression(PatronNombre, ErrorMessage = "Los apellidos solo pueden tener letras.")]
    public string Apellidos { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tu correo."),
     EmailAddress(ErrorMessage = "Ingresa un correo válido."),
     StringLength(254, ErrorMessage = "Máximo 254 caracteres."),
     Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Ingresa una contraseña."),
     MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres."),
     DataType(DataType.Password), Display(Name = "Contraseña")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Confirma tu contraseña."),
     Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden."),
     DataType(DataType.Password), Display(Name = "Confirmar contraseña")]
    public string? ConfirmarPassword { get; set; }

    // Opcional, pero si lo escriben: celular peruano de 9 digitos que empieza con 9
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "Ingresa un celular de 9 dígitos que empiece con 9."),
     Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [Display(Name = "Dirección"), StringLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string? Direccion { get; set; }
}
