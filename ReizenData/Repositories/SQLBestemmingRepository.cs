using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLBestemmingRepository(ReizenDbContext context) : IBestemmingRepository
{
    public async Task<Bestemming?> Get(string code)
        => await context.Bestemmingen.FindAsync(code);

    public async Task<IEnumerable<Bestemming>> GetBestemmingenVanLand(int landId)
        => await context.Bestemmingen
                    .Where(b => b.Landid == landId)
                    .OrderBy(b => b.Plaats)
                    .AsNoTracking()
                    .ToListAsync();
}
