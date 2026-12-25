using System.ComponentModel.DataAnnotations;

namespace GymManagementMVC.ViewModels;

public class UpdatePlanViewModel
{
    public int Id { get; set; }

    [Display(Name = "Plan name")]
    public string PlanName { get; set; } = "";

    [Required(ErrorMessage = "Please enter the description.")]
    [StringLength(200, ErrorMessage = "Description cannot be longer than 200 characters.")]
    public string Description { get; set; } = "";

    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
    [Display(Name = "Duration (days)")]
    public int DurationDays { get; set; }

    [Range(1, 100000, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
}
