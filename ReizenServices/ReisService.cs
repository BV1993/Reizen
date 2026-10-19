using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class ReisService
{
    private readonly IReisRepository _reisRepository;
    public ReisService(IReisRepository reisRepository)
    {
        _reisRepository = reisRepository;
    }

    public Reis? Get(int id)
        => _reisRepository.Get(id);

    public IEnumerable<Reis> GetReizenVanBestemming(string code)
        => _reisRepository.GetReizenVanBestemming(code);

    public void AddReizigers(int reisId, int aantalVolwassenen, int aantalKinderen)
        => _reisRepository.AddReizigers(reisId, aantalVolwassenen, aantalKinderen);
}
