using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IReisRepository
{
    public Task<Reis?> Get(int id);
    public Task<IEnumerable<Reis>> GetReizenVanBestemming(string code);
    public Task AddReizigers(int reisId, int aantalVolwassenen, int aantalKinderen);
}
