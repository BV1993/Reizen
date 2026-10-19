using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class WerelddeelService
{
    private readonly IWerelddeelRepository _werelddeelRepository;
    public WerelddeelService(IWerelddeelRepository werelddeelRepository)
    {
        _werelddeelRepository = werelddeelRepository;
    }

    public Werelddeel Get(int id)
        => _werelddeelRepository.Get(id);

    public IEnumerable<Werelddeel> GetAll()
        => _werelddeelRepository.GetAll();
}
