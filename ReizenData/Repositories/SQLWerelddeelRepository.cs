using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLWerelddeelRepository(ReizenDbContext context) : IWerelddeelRepository
{
    public Werelddeel? Get(int id)
        => context.Werelddelen.Find(id);

    public IEnumerable<Werelddeel> GetAll()
        => context.Werelddelen
                .OrderBy(w => w.Naam)
                .AsNoTracking();
}
