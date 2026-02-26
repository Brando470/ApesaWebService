using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

public class PersonDto
{
    [Required]
    public string Nombre { get; set; }

    [Required]
    public string FechaNacimiento { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }
}