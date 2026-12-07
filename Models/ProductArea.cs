namespace FeatureRequestForum.Models;
using System.ComponentModel.DataAnnotations;

// This enum represents the different product areas that a feature request can belong to.
public enum ProductArea
{
    [Display(Name = "POS")]POS = 0,
    [Display(Name = "Online")]Online = 1,
    [Display(Name = "PocketPad")]PocketPad = 2,
    [Display(Name = "PocketStock")]PocketStock = 3,
    [Display(Name = "Loyalty")]Loyalty = 4,
    [Display(Name = "IKM")]IKM = 5,
    [Display(Name = "Other")]Other = 6
}