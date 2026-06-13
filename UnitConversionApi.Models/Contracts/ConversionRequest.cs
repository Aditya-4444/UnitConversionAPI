using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace UnitConversionApi.Models.Contracts
{
    public sealed record ConversionRequest
    {
        [Required]
        public double value { get; set; }

        [Required]
        public string From { get; set; } = string.Empty;

        [Required]
        public string To { get; set; } = string.Empty;
    }
}
