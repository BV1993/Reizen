using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLReisRepository(ReizenDbContext context) : IReisRepository
{
    public Reis? Get(int id)
        => context.Reizen
                .Include(r => r.BestemmingcodeNavigation)
                .FirstOrDefault(r => r.Id == id);

    public IEnumerable<Reis> GetReizenVanBestemming(string code)
        => context.Reizen
                .Where(r => r.Bestemmingcode == code)
                .OrderBy(r => r.Vertrek)
                .AsNoTracking();

    public void AddReizigers(int reisId, int aantalVolwassenen, int aantalKinderen)
    {
        var reis = context.Reizen.Find(reisId);
        reis.AantalVolwassenen += aantalVolwassenen;
        reis.AantalKinderen += aantalKinderen;
        context.Update(reis);
        context.SaveChanges();
    }
}
