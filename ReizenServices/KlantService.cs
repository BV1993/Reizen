using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class KlantService
{
    private readonly IKlantRepository _klantRepository;
    public KlantService(IKlantRepository klantRepository)
    {
        _klantRepository = klantRepository;
    }

    public Klant? Get(int id)
        => _klantRepository.Get(id);

    public IEnumerable<Klant> GetKlantenMetInFamilienaam(string zoekterm)
        => _klantRepository.GetKlantenMetInFamilienaam(zoekterm);
}
