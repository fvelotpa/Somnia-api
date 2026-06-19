using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "codart")]
[Table("ZRD_TempDbLavInt")]
public partial class ZRD_TempDbLavInt
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    public double? TotTempLavInt { get; set; }
}
