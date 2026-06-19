using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ArtMod")]
public partial class ArtMod
{
    [StringLength(255)]
    public string? CODART { get; set; }

    [StringLength(255)]
    public string? COMP { get; set; }

    public double? NQTA { get; set; }
}
