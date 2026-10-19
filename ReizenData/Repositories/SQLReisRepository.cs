using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLReisRepository:IReisRepository
{
    private readonly ReizenDbContext _context;
    public SQLReisRepository(ReizenDbContext context)
    {
        _context = context;
    }

    public Reis? Get(int id)
        => _context.Reizen
                .Include(r => r.BestemmingcodeNavigation)
                .FirstOrDefault(r => r.Id == id);

    public IEnumerable<Reis> GetReizenVanBestemming(string code)
        => _context.Reizen
                .Where(r => r.Bestemmingcode == code)
                .OrderBy(r => r.Vertrek)
                .AsNoTracking();

    public void AddReizigers(int reisId, int aantalVolwassenen, int aantalKinderen)
    {
        var reis = _context.Reizen.Find(reisId);
        reis.AantalVolwassenen += aantalVolwassenen;
        reis.AantalKinderen += aantalKinderen;
        _context.Update(reis);
        _context.SaveChanges();
    }
}
