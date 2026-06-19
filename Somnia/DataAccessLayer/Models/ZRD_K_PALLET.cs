using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDPALLET", "IDTEST", "NUMPALLET")]
[Table("ZRD_K_PALLET")]
public partial class ZRD_K_PALLET
{
    [Key]
    public int IDPALLET { get; set; }

    [Key]
    public int IDTEST { get; set; }

    [Key]
    public int NUMPALLET { get; set; }

    public double? PDIMX { get; set; }

    public double? PDIMY { get; set; }

    public double? PDIMZ { get; set; }

    public double? PESOL { get; set; }

    public double? PESON { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? RIFERIMENTO { get; set; }

    [StringLength(400)]
    [Unicode(false)]
    public string? NOTA { get; set; }

    public int? TotQtaBox { get; set; }

    public int? TotQtaColli { get; set; }
}
