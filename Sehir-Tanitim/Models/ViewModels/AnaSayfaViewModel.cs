using System.Collections.Generic;
using Sehir_Tanitim.Models.Siniflar;

namespace Sehir_Tanitim.Models.ViewModels
{
    public class AnaSayfaViewModel
    {
        public List<Slider> Sliderlar { get; set; }

        public List<TouristPlace> Yerler { get; set; }

        public Population SonNufus { get; set; }

        public int IlceSayisi { get; set; }

        public int YerSayisi { get; set; }
    }
}
