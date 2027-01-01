using System.ComponentModel.DataAnnotations;

namespace Sehir_Tanitim.Models.Siniflar
{
    public class Slider
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Bir görsel yükleyin veya bağlantısını yazın.")]
        [GorselAdresi]
        public string FotoUrl { get; set; }
    }
}
