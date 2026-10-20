using ReizenData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReizenData.Repositories;

public interface IWerelddeelRepository
{
    Task<Werelddeel?> Get(int id);
    Task<IEnumerable<Werelddeel>> GetAll();
}
