using System.ComponentModel.DataAnnotations;
using BibliotecaVirtual.Domain.Enums;

namespace BibliotecaVirtual.Application.DTOs.Users;

public class CreateUserDto
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; }

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
}