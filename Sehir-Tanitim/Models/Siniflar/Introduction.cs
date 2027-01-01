using System.ComponentModel.DataAnnotations;

namespace Sehir_Tanitim.Models.Siniflar
{
    public class Introduction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Açıklama alanı zorunludur.")]
        public string Description { get; set; }
    }
}
