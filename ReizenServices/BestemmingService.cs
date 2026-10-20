using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class BestemmingService(IBestemmingRepository bestemmingRepository)
{
    public async Task<Bestemming?> Get(string code)
        => await bestemmingRepository.Get(code);

    public async Task<IEnumerable<Bestemming>> GetBestemmingenVanLand(int landId)
        => await bestemmingRepository.GetBestemmingenVanLand(landId);
}
