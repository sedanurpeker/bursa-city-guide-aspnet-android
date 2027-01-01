using System.ComponentModel.DataAnnotations;

namespace Sehir_Tanitim.Models
{
    /// <summary>İnternet bağlantısını (https://...) veya projedeki bir görseli (~/Content/...) kabul eder.</summary>
    public class GorselAdresiAttribute : RegularExpressionAttribute
    {
        public GorselAdresiAttribute()
            : base(@"(https?://|~/Content/)\S+")
        {
            ErrorMessage = "Geçerli bir görsel bağlantısı girin.";
        }
    }
}
