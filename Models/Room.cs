namespace WebApplication4.Models;

using System.ComponentModel.DataAnnotations;


public class Room
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa sali jest wymagana.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Kod budynku jest wymagany.")]
    public string BuildingCode { get; set; }

    public int Floor { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "pojemność musi byc wieksza od zera")]
    public int Capacity { get; set; }

    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }
}