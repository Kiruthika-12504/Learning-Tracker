namespace BlazorApp3.Models;
using System.ComponentModel.DataAnnotations;

public class User
{
    [Required]
    [StringLength(20, MinimumLength = 4)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}