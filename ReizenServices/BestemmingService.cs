using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class BestemmingService(IBestemmingRepository bestemmingRepository)
{
    public Bestemming? Get(string code)
        => bestemmingRepository.Get(code);

    public IEnumerable<Bestemming> GetBestemmingenVanLand(int landId)
        => bestemmingRepository.GetBestemmingenVanLand(landId);
}
