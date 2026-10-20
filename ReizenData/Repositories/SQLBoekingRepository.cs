using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public class SQLBoekingRepository(ReizenDbContext context) : IBoekingRepository
{
    public async Task<int> Add(int reisId, int klantId, DateOnly geboektOp, int aantalVolwassenen, int aantalKinderen, bool annulatieVerzekering)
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
        await context.Boekingen.AddAsync(boeking);
        await context.SaveChangesAsync();
        return boeking.Id;
    }
}
