using System.ComponentModel.DataAnnotations;

namespace Sehir_Tanitim.Models.Siniflar
{
    public class District
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İlçe adı boş geçilemez.")]
        [StringLength(100)]
        public string Ad { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Nüfus sıfırdan küçük olamaz.")]
        public int Nufus { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Yüzölçümü sıfırdan küçük olamaz.")]
        public int YuzOlcumu { get; set; }
    }
}
