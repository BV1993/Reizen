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

    public async Task<IEnumerable<Bestemming>> GetBestemmingenMet(string zoekterm)
        => await context.Bestemmingen
                    .Include(b => b.Land)
                    .ThenInclude(l => l.Werelddeel)
                    .Where(b => b.Plaats.Contains(zoekterm))
                    .OrderBy(b => b.Plaats)
                    .ThenBy(b => b.Land)
                    .AsNoTracking()
                    .ToListAsync();
}
