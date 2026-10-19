using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLBestemmingRepository : IBestemmingRepository
{
    private readonly ReizenDbContext _context;
    public SQLBestemmingRepository(ReizenDbContext context)
    {
        _context = context;
    }

    public Bestemming? Get(string code)
        => _context.Bestemmingen.Find(code);

    public IEnumerable<Bestemming> GetBestemmingenVanLand(int landId)
        => _context.Bestemmingen
                .Where(b => b.Landid == landId)
                .OrderBy(b => b.Plaats)
                .AsNoTracking();
}
