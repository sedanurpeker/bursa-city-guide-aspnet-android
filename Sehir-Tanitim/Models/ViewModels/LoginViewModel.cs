using System.ComponentModel.DataAnnotations;

namespace Sehir_Tanitim.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email alanı boş geçilemez.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre alanı boş geçilemez.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; }
    }
}
