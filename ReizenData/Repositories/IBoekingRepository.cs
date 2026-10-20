using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IBoekingRepository
{
    public Task<int> Add(
        int reisId,
        int klantId,
        DateOnly geboektOp,
        int aantalVolwassenen,
        int aantalKinderen,
        bool annulatieVerzekering
    );
}
