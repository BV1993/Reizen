using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IWerelddeelRepository
{
    Werelddeel? Get(int id);
    IEnumerable<Werelddeel> GetAll();
}
