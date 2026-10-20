using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLLandRepository(ReizenDbContext context) : ILandRepository
{
    public Land? Get(int id)
        => context.Landen.Find(id);

    public IEnumerable<Land> GetLandenVanWerelddeel(int werelddeelId)
        => context.Landen
                .Where(l => l.Werelddeelid == werelddeelId)
                .OrderBy(l => l.Naam)
                .AsNoTracking();
}
