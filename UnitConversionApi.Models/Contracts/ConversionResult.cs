using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConversionApi.Models.Contracts;

public sealed record ConversionResult(
    double Value,
    string From,
    string To,
    double Result,
    string category
    );
