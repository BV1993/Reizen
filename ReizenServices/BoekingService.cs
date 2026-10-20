using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class BoekingService(IBoekingRepository boekingRepository)
{
    public async Task<int> Add(int reisId, int klantId, DateOnly geboektOp, int aantalVolwassenen, int aantalKinderen, bool annulatieVerzekering)
        => await boekingRepository.Add(reisId, klantId, geboektOp, aantalVolwassenen, aantalKinderen, annulatieVerzekering);
}
