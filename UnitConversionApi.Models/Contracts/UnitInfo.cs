using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConversionApi.Models.Contracts;

public sealed record UnitInfo
(
    string Symbol,
    string Name,
    string Category,
    IReadOnlyCollection<string> Aliases
);