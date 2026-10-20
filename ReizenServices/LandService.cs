using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class LandService(ILandRepository landRepository)
{
    public Land? Get(int id)
        => landRepository.Get(id);
    public IEnumerable<Land> GetLandenVanWerelddeel(int werelddeelId)
        => landRepository.GetLandenVanWerelddeel(werelddeelId);
}
