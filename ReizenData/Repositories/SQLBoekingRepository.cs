using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLBoekingRepository:IBoekingRepository
{
    private readonly ReizenDbContext _context;
    public SQLBoekingRepository(ReizenDbContext context)
    {
        _context = context;
    }

    public void Add(int reisId, int klantId, DateOnly geboektOp, int aantalVolwassenen, int aantalKinderen, bool annulatieVerzekering)
    {
        _context.Boekingen.Add(new Boeking()
        {
            Reisid = reisId,
            Klantid = klantId,
            GeboektOp = geboektOp,
            AantalVolwassenen = aantalVolwassenen,
            AantalKinderen = aantalKinderen,
            AnnulatieVerzekering = annulatieVerzekering
        });
        _context.SaveChanges();
    }
}
