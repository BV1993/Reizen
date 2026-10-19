using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLLandRepository : ILandRepository
{
    private readonly ReizenDbContext _context;
    public SQLLandRepository(ReizenDbContext context)
    {
        _context = context;
    }

    public Land? Get(int id)
        => _context.Landen.Find(id);

    public IEnumerable<Land> GetLandenVanWerelddeel(int werelddeelId)
        => _context.Landen
                .Where(l => l.Werelddeelid == werelddeelId)
                .OrderBy(l => l.Naam)
                .AsNoTracking();
}
