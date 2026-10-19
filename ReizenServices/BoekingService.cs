using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class BoekingService
{
    private readonly IBoekingRepository _boekingRepository;
    public BoekingService(IBoekingRepository boekingRepository)
    {
        _boekingRepository = boekingRepository;
    }

    public void Add(int reisId, int klantId, DateOnly geboektOp, int aantalVolwassenen, int aantalKinderen, bool annulatieVerzekering)
        => _boekingRepository.Add(reisId, klantId, geboektOp, aantalVolwassenen, aantalKinderen, annulatieVerzekering);
}
