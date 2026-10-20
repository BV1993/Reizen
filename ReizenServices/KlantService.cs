using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class KlantService(IKlantRepository klantRepository)
{
    public async Task<Klant?> Get(int id)
        => await klantRepository.Get(id);

    public async Task<IEnumerable<Klant>> GetKlantenMetInFamilienaam(string zoekterm)
        => await klantRepository.GetKlantenMetInFamilienaam(zoekterm);
}
