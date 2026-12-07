namespace FeatureRequestForum.Models;
using System.ComponentModel.DataAnnotations;

// This enum represents the different statuses that a feature request can have.
public enum RequestStatus
{
    New = 0,
    [Display(Name = "Under Review")]UnderReview = 1,
    [Display(Name = "Planned")]Planned = 2,
    [Display(Name = "In Progress")]InProgress = 3,
    [Display(Name = "Completed")]Completed = 4,
    [Display(Name = "Declined")]Declined = 5
}