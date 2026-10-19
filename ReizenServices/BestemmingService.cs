using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class BestemmingService
{
    private readonly IBestemmingRepository _bestemmingRepository;
    public BestemmingService(IBestemmingRepository bestemmingRepository)
    {
        _bestemmingRepository = bestemmingRepository;
    }

    public Bestemming? Get(string code)
        => _bestemmingRepository.Get(code);

    public IEnumerable<Bestemming> GetBestemmingenVanLand(int landId)
        => _bestemmingRepository.GetBestemmingenVanLand(landId);
}
