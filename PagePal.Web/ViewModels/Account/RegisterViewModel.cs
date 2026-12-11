using System.ComponentModel.DataAnnotations;

namespace PagePal.Web.ViewModels.Account;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Въведете име и фамилия.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Името трябва да е между {2} и {1} символа.")]
    [Display(Name = "Име и фамилия")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете имейл адрес.")]
    [EmailAddress(ErrorMessage = "Въведете валиден имейл адрес.")]
    [Display(Name = "Имейл")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете парола.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Паролата трябва да е поне {2} символа.")]
    [DataType(DataType.Password)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Повторете паролата.")]
    [DataType(DataType.Password)]
    [Display(Name = "Повторете паролата")]
    [Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
