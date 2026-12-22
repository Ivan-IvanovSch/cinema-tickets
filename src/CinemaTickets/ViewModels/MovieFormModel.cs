using System.ComponentModel.DataAnnotations;
using cinemaTickets.Data.Enums;

namespace cinemaTickets.ViewModels;

public sealed class MovieFormModel : IValidatableObject
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
    [Required, Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? Price { get; set; }
    [Required, Display(Name = "Image URL")]
    public string ImageURL { get; set; } = string.Empty;
    [Required, DataType(DataType.Date), Display(Name = "Start Date")]
    public DateTime? StartDate { get; set; }
    [Required, DataType(DataType.Date), Display(Name = "End Date")]
    public DateTime? EndDate { get; set; }
    [Required, EnumDataType(typeof(MovieCategory)), Display(Name = "Category")]
    public MovieCategory? MovieCategory { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Cinema")]
    public int CinemaId { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Producer")]
    public int ProducerId { get; set; }
    [Display(Name = "Actors")]
    public List<int> ActorIds { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate <= StartDate)
            yield return new ValidationResult("End date must be after start date.", [nameof(EndDate)]);
    }
}
