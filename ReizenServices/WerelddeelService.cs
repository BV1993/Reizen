using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class WerelddeelService(IWerelddeelRepository werelddeelRepository)
{
    public Werelddeel Get(int id)
        => werelddeelRepository.Get(id);

    public IEnumerable<Werelddeel> GetAll()
        => werelddeelRepository.GetAll();
}
