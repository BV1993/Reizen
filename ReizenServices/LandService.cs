using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class LandService(ILandRepository landRepository)
{
    public async Task<Land?> Get(int id)
        => await landRepository.Get(id);
    public async Task<IEnumerable<Land>> GetLandenVanWerelddeel(int werelddeelId)
        => await landRepository.GetLandenVanWerelddeel(werelddeelId);
}
