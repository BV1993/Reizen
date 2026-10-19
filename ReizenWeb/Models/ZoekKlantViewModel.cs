using ReizenData.Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace ReizenWeb.Models;

public class ZoekKlantViewModel
{
    public int ReisId { get; set; }
    // Info boven zoekformulier
    public string Bestemming { get; set; }
    public DateOnly Vertrek { get; set; }
    public int AantalDagen { get; set; }
    [DisplayFormat(DataFormatString = "{0:# ##0}")]
    public decimal PrijsPerPersoon { get; set; }
    //Zoekformulier
    [Display(Name = "Famillienaam bevat:")]
    [Required(ErrorMessage = "Gelieve een zoekterm in te vullen!")]
    public string Zoekterm { get; set; }
    public IEnumerable<Klant> Klanten { get; set; } = new List<Klant>();
}
