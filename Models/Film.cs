using System.ComponentModel.DataAnnotations;

namespace BazaFilmow.Models;

public class Film
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tytuł jest wymagany")]
    [StringLength(100)]
    [Display(Name = "Tytuł filmu")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Długość filmu jest wymagana")]
    [Range(1, 600, ErrorMessage = "Długość musi wynosić od 1 do 600 minut")]
    [Display(Name = "Długość filmu (minuty)")]
    public int Duration { get; set; }

    [Required(ErrorMessage = "Reżyser jest wymagany")]
    [StringLength(100)]
    [Display(Name = "Reżyser")]
    public string Director { get; set; } = string.Empty;
}