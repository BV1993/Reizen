using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class ReisService(IReisRepository reisRepository)
{
    public async Task<Reis?> Get(int id)
        =>  await reisRepository.Get(id);

    public async Task<IEnumerable<Reis>> GetReizenVanBestemming(string code)
        => await reisRepository.GetReizenVanBestemming(code);

    public async Task AddReizigers(int reisId, int aantalVolwassenen, int aantalKinderen)
        => await reisRepository.AddReizigers(reisId, aantalVolwassenen, aantalKinderen);
}
