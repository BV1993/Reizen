using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLBestemmingRepository(ReizenDbContext context) : IBestemmingRepository
{
    public Bestemming? Get(string code)
        => context.Bestemmingen.Find(code);

    public IEnumerable<Bestemming> GetBestemmingenVanLand(int landId)
        => context.Bestemmingen
                .Where(b => b.Landid == landId)
                .OrderBy(b => b.Plaats)
                .AsNoTracking();
}
