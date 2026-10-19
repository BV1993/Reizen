using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface ILandRepository
{
    Land? Get(int id);
    IEnumerable<Land> GetLandenVanWerelddeel(int werelddeelId);
}
