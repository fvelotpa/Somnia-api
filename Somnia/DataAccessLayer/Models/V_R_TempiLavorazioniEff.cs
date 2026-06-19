using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_R_TempiLavorazioniEff
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public short Linea { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Desc_Linea { get; set; }

    public int? CodLavo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Desc_Lavo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    public double Qta { get; set; }

    public double? TempoU { get; set; }

    public double? TotTempo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Tk { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DataDoc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Se { get; set; } = null!;

    public int NumDoc { get; set; }

    public short? Maga { get; set; }

    public short? CodCentLAv { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? DescCDL { get; set; }

    [Column(TypeName = "money")]
    public decimal? CostoOra { get; set; }

    public double lce_tempese { get; set; }

    public double lce_tempesees { get; set; }
}
