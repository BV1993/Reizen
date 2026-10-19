using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IReisRepository
{
    public Reis? Get(int id);
    public IEnumerable<Reis> GetReizenVanBestemming(string code);
}
