using Microsoft.AspNetCore.Antiforgery;
using ReizenData.Models;
using System.ComponentModel.DataAnnotations;

namespace ReizenWeb.Models;

public class ZoekBestemmingViewModel
{
    [Required(ErrorMessage = "{0} is verplicht in te vullen!")]
    public string Zoekterm { get; set; }
    public IEnumerable<Bestemming> Bestemmingen { get; set; } = new List<Bestemming>();
}
