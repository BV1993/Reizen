using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLKlantRepository:IKlantRepository
{
    private readonly ReizenDbContext _context;
    public SQLKlantRepository(ReizenDbContext context)
    {
        _context = context;
    }

    public Klant? Get(int id)
        => _context.Klanten
                .Include(k => k.Woonplaats)
                .FirstOrDefault(k => k.Id == id);

    public IEnumerable<Klant> GetKlantenMetInFamilienaam(string zoekterm)
        => _context.Klanten
                .Include(k => k.Woonplaats)
                .Where(k => k.Familienaam.Contains(zoekterm))
                .OrderBy(k => k.Familienaam)
                .ThenBy(k => k.Voornaam)
                .AsNoTracking();
}
