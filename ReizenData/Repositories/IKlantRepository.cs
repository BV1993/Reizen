using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IKlantRepository
{
    public Task<Klant?> Get(int id);
    public Task<IEnumerable<Klant>> GetKlantenMetInFamilienaam(string zoekterm);
}
