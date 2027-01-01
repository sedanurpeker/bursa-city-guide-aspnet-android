using System.ComponentModel.DataAnnotations;

namespace Sehir_Tanitim.Models.Siniflar
{
    public class TouristPlace
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı boş geçilemez.")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Açıklama alanı boş geçilemez.")]
        public string Aciklama { get; set; }

        [GorselAdresi]
        public string GorselUrl { get; set; }
    }
}
