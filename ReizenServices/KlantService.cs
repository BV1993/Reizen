using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class KlantService(IKlantRepository klantRepository)
{
    public Klant? Get(int id)
        => klantRepository.Get(id);

    public IEnumerable<Klant> GetKlantenMetInFamilienaam(string zoekterm)
        => klantRepository.GetKlantenMetInFamilienaam(zoekterm);
}
