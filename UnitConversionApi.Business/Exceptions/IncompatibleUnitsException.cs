using System;
using System.Collections.Generic;
using System.Text;
using UnitConversionApi.Models;

namespace UnitConversionApi.Business.Exceptions;

public sealed class IncompatibleUnitsException(UnitDefinition from, UnitDefinition to) :
    Exception($"Cannot convert between '{from.Symbol}'({to.Category}) and '{to.Symbol}' ({to.Category}): unit belongs to different categories.");
    
