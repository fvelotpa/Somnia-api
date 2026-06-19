using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_Listini_20_21_Fornitore
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string? ar_codalt { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string ar_descr { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string ar_unmis { get; set; } = null!;

    public int ar_forn { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_makebuy { get; set; } = null!;

    public double ar_perqta { get; set; }

    public short? lc_listino { get; set; }

    public double? lc_daquant { get; set; }

    public double? lc_aquant { get; set; }

    public double? PrezzoU { get; set; }

    public double? Expr1 { get; set; }

    public double? Expr2 { get; set; }

    public double? List_For { get; set; }
}
