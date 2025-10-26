using System.ComponentModel;

namespace Common.Domain
{
    public enum VrstaKomponente
    {
        Ekran,
        Procesor,
        Memorija,
        [Description("Hard disk")]
        Hard_disk,
        [Description("Grafička karta")]
        Graficka_karta,
    }
}
