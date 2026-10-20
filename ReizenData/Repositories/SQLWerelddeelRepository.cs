using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLWerelddeelRepository(ReizenDbContext context) : IWerelddeelRepository
{
    public async Task<Werelddeel?> Get(int id)
        => await context.Werelddelen.FindAsync(id);

    public async Task<IEnumerable<Werelddeel>> GetAll()
        => await context.Werelddelen
                    .OrderBy(w => w.Naam)
                    .AsNoTracking()
                    .ToListAsync();
    }
