using Microsoft.EntityFrameworkCore;
using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLKlantRepository(ReizenDbContext context) : IKlantRepository
{
    public Klant? Get(int id)
        => context.Klanten
                .Include(k => k.Woonplaats)
                .FirstOrDefault(k => k.Id == id);

    public IEnumerable<Klant> GetKlantenMetInFamilienaam(string zoekterm)
        => context.Klanten
                .Include(k => k.Woonplaats)
                .Where(k => k.Familienaam.Contains(zoekterm))
                .OrderBy(k => k.Familienaam)
                .ThenBy(k => k.Voornaam)
                .AsNoTracking();
}
