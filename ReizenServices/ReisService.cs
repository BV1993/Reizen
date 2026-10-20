using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class ReisService(IReisRepository reisRepository)
{
    public Reis? Get(int id)
        => reisRepository.Get(id);

    public IEnumerable<Reis> GetReizenVanBestemming(string code)
        => reisRepository.GetReizenVanBestemming(code);

    public void AddReizigers(int reisId, int aantalVolwassenen, int aantalKinderen)
        => reisRepository.AddReizigers(reisId, aantalVolwassenen, aantalKinderen);
}
