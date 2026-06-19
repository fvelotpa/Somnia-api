using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_TPA_LIST_20_21_FOR")]
public partial class Z_TPA_LIST_20_21_FOR
{
    [StringLength(50)]
    public string? codditt { get; set; }

    [StringLength(50)]
    public string? ar_codart { get; set; }

    [StringLength(50)]
    public string? ar_codalt { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? ar_descr { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ar_unmis { get; set; }

    public int? ar_forn { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_makebuy { get; set; }

    public int? ar_perqta { get; set; }

    public double? lc_daquant { get; set; }

    public double? lc_aquant { get; set; }

    public double? List20PrezzoU { get; set; }

    public double? List21PrezzoU { get; set; }

    public double? Da_qta_For { get; set; }

    public double? A_qta_For { get; set; }

    public double? CostoFor { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? descFor { get; set; }
}
