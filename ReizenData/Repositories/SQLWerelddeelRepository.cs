using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLWerelddeelRepository : IWerelddeelRepository
{
    private readonly ReizenDbContext _context;
    public SQLWerelddeelRepository(ReizenDbContext context)
    {
        _context = context;
    }

    public Werelddeel? Get(int id)
        => _context.Werelddelen.Find(id);

    public IEnumerable<Werelddeel> GetAll()
        => _context.Werelddelen
                .OrderBy(w => w.Naam)
                .AsNoTracking();
}
