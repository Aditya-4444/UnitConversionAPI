using System;
using System.Collections.Generic;
using System.Text;
using UnitConversionApi.Models;

namespace UnitConversionApi.Business.Registry
{
    public interface IUnitRegistry
    {
        IReadOnlyCollection<UnitDefinition> GetAll();
        UnitDefinition? Find(string symbolorName);
    }
}
