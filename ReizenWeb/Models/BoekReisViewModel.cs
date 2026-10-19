using ReizenData.Models;
using System.ComponentModel.DataAnnotations;

namespace ReizenWeb.Models;

public class BoekReisViewModel
{
    // Info voor verwerking
    public int ReisId { get; set; }
    public int KlantId { get; set; }
    // Info boven zoekformulier
    public string Bestemming { get; set; }
    public DateOnly Vertrek { get; set; }
    public int AantalDagen { get; set; }
    [DisplayFormat(DataFormatString = "{0:# ##0}")]
    public decimal PrijsPerPersoon { get; set; }
    public string KlantNaam { get; set; }
    public string KlantAdres { get; set; }
    public string KlantWoonplaats { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Minstens 1 volwassen reiziger!")]
    public int AantalVolwassenen { get; set; }
    [Range(0,int.MaxValue, ErrorMessage = "Een negatief aantal kinderen mag niet!")]
    public int AantalKinderen { get; set; }
    public bool AnnulatieVerzekering { get; set; }
}
