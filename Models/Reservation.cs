namespace WebApplication4.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


public class Reservation : IValidatableObject
{
    public int Id { get; set; }
    public int RoomId { get; set; }

    [Required(ErrorMessage = "nazwa organizatora jest wymagana.")]
    public string OrganizerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "temat jest wymagany.")]
    public string Topic { get; set; } =  string.Empty;

    public DateTime Date { get; set; } 
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    
    [Required(ErrorMessage = "status jest wymagany")]
    public string Status { get; set; } =  String.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "czas zakonczenia musi byc pozniejszy niż czas rozpoczecia",
                new[] { nameof(EndTime) });
        }
    }
}