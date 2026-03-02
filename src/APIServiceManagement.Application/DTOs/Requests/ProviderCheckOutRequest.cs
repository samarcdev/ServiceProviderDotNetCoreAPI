using System.ComponentModel.DataAnnotations;

namespace APIServiceManagement.Application.DTOs.Requests;

public class ProviderCheckOutRequest
{
    [Required(ErrorMessage = "Confirmation is required for check-out")]
    public bool? IsConfirmed { get; set; }

    [Required(ErrorMessage = "Confirmation message is required for check-out")]
    [MinLength(3, ErrorMessage = "Confirmation message must be at least 3 characters")]
    public string? ConfirmationMessage { get; set; }

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
    public double? Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
    public double? Longitude { get; set; }
}
