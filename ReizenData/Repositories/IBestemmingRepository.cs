using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IBestemmingRepository
{
    public Bestemming? Get(string code);
    public IEnumerable<Bestemming> GetBestemmingenVanLand(int landId);
}
