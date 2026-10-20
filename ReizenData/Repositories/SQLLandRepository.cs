using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLLandRepository(ReizenDbContext context) : ILandRepository
{
    public async Task<Land?> Get(int id)
        => await context.Landen.FindAsync(id);

    public async Task<IEnumerable<Land>> GetLandenVanWerelddeel(int werelddeelId)
        => await context.Landen
                    .Where(l => l.Werelddeelid == werelddeelId)
                    .OrderBy(l => l.Naam)
                    .AsNoTracking()
                    .ToListAsync();
}
