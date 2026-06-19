using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_CostoRiparazioni_NoGar
{
    [StringLength(24)]
    [Unicode(false)]
    public string? ID { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int tm_conto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string an_descr1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tm_tipork { get; set; } = null!;

    public short tm_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tm_serie { get; set; } = null!;

    public int tm_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tm_datdoc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tm_riferim { get; set; }

    public double? Qta { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValoreDOC_LAV { get; set; }

    [Column(TypeName = "money")]
    public decimal? ValoreDOC_MP { get; set; }

    [Column(TypeName = "money")]
    public decimal? TotCostoDOC { get; set; }

    public double? ValoreLIST_LAV { get; set; }

    public double? ValoreLIST_MP { get; set; }

    public double? TotCostoList { get; set; }

    public double? OreLavorate { get; set; }
}
