using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLBoekingRepository(ReizenDbContext context) : IBoekingRepository
{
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
        context.Boekingen.Add(boeking);
        context.SaveChanges();
        return boeking.Id;
    }
}
