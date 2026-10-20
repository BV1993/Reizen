using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IBestemmingRepository
{
    public Task<Bestemming?> Get(string code);
    public Task<IEnumerable<Bestemming>> GetBestemmingenVanLand(int landId);
    public Task<IEnumerable<Bestemming>> GetBestemmingenMet(string zoekterm);
}
