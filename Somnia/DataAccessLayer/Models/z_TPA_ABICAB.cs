using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_TPA_ABICAB")]
public partial class z_TPA_ABICAB
{
    public int AbcAbi { get; set; }

    public int AbcCab { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AbcBanc { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? AbcFiliale { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? AbcIndir { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? AbcCap { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? AbcLocalita { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? AbcComune { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? AbcProv { get; set; }

    public short AbcAbichk { get; set; }

    public double AbcCabchk { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? AbcStato { get; set; }

    [StringLength(14)]
    [Unicode(false)]
    public string? AbcSwift { get; set; }

    public int AbcCabhq { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? AbcTelef { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? AbcFax { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? AbcIndpost { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? AbcNote { get; set; }
}
