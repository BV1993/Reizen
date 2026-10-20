using ReizenData.Models;
using ReizenData.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenServices;

public class WerelddeelService(IWerelddeelRepository werelddeelRepository)
{
    public async Task<Werelddeel?> Get(int id)
        => await werelddeelRepository.Get(id);

    public async Task<IEnumerable<Werelddeel>> GetAll()
        => await werelddeelRepository.GetAll();
}
