using System.ComponentModel.DataAnnotations;

namespace Sehir_Tanitim.Models.Siniflar
{
    public class Population
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Yıl alanı boş geçilemez.")]
        [Range(1900, 2100, ErrorMessage = "Yıl 1900-2100 arasında olmalıdır.")]
        public int Yil { get; set; }

        [Required(ErrorMessage = "Nüfus sayısı boş geçilemez.")]
        [Range(0, int.MaxValue, ErrorMessage = "Nüfus sayısı sıfırdan küçük olamaz.")]
        public int NufusSayisi { get; set; }

        [Required(ErrorMessage = "Kadın sayısı boş geçilemez.")]
        [Range(0, int.MaxValue, ErrorMessage = "Kadın sayısı sıfırdan küçük olamaz.")]
        public int KadinSayisi { get; set; }

        [Required(ErrorMessage = "Erkek sayısı boş geçilemez.")]
        [Range(0, int.MaxValue, ErrorMessage = "Erkek sayısı sıfırdan küçük olamaz.")]
        public int ErkekSayisi { get; set; }
    }
}
