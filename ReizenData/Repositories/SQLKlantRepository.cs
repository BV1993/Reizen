using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLKlantRepository(ReizenDbContext context) : IKlantRepository
{
    public async Task<Klant?> Get(int id)
        => await context.Klanten
                    .Include(k => k.Woonplaats)
                    .FirstOrDefaultAsync(k => k.Id == id);

    public async Task<IEnumerable<Klant>> GetKlantenMetInFamilienaam(string zoekterm)
        => await context.Klanten
                    .Include(k => k.Woonplaats)
                    .Where(k => k.Familienaam.Contains(zoekterm))
                    .OrderBy(k => k.Familienaam)
                    .ThenBy(k => k.Voornaam)
                    .AsNoTracking()
                    .ToListAsync();
}
