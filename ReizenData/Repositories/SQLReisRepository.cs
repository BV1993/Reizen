using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLReisRepository(ReizenDbContext context) : IReisRepository
{
    public async Task<Reis?> Get(int id)
        => await context.Reizen
                    .Include(r => r.BestemmingcodeNavigation)
                    .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IEnumerable<Reis>> GetReizenVanBestemming(string code)
        => await context.Reizen
                    .Where(r => r.Bestemmingcode == code)
                    .OrderBy(r => r.Vertrek)
                    .AsNoTracking()
                    .ToListAsync();

    public async Task AddReizigers(int reisId, int aantalVolwassenen, int aantalKinderen)
    {
        var reis = context.Reizen.Find(reisId);
        reis.AantalVolwassenen += aantalVolwassenen;
        reis.AantalKinderen += aantalKinderen;
        context.Update(reis);
        await context.SaveChangesAsync();
    }
}
