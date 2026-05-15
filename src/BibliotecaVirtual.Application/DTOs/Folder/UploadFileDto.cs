using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Application.DTOs.Files;

public class UploadFileDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public Guid FolderId { get; set; }

    [Required]
    public IFormFile File { get; set; } = null!;
}