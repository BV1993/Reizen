using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class LandService
{
    private readonly ILandRepository _landRepository;
    public LandService(ILandRepository landRepository)
    {
        _landRepository = landRepository;
    }

    public Land? Get(int id)
        => _landRepository.Get(id);
    public IEnumerable<Land> GetLandenVanWerelddeel(int werelddeelId)
        => _landRepository.GetLandenVanWerelddeel(werelddeelId);
}
