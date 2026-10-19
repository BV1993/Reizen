using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IKlantRepository
{
    public Klant? Get(int id);
    public IEnumerable<Klant> GetKlantenMetInFamilienaam(string zoekterm);
}
