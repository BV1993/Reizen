using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface ILandRepository
{
    Task<Land?> Get(int id);
    Task<IEnumerable<Land>> GetLandenVanWerelddeel(int werelddeelId);
}
