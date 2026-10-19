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

    public int Add(int reisId, int klantId, DateOnly geboektOp, int aantalVolwassenen, int aantalKinderen, bool annulatieVerzekering)
    {
        Boeking boeking = new Boeking()
        {
            Reisid = reisId,
            Klantid = klantId,
            GeboektOp = geboektOp,
            AantalVolwassenen = aantalVolwassenen,
            AantalKinderen = aantalKinderen,
            AnnulatieVerzekering = annulatieVerzekering
        };
        _context.Boekingen.Add(boeking);
        _context.SaveChanges();
        return boeking.Id;
    }
}
