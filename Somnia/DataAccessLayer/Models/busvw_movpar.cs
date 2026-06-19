using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_movpar
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    public short mm_anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    public int mm_numdoc { get; set; }

    public int mm_riga { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string mm_codvpar { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prezzo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont3 { get; set; }

    public short mm_codiva { get; set; }

    public short mm_controp { get; set; }

    public int mm_mariga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_stasino { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string mm_codcfam { get; set; } = null!;

    public int mm_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }

    public int mm_contocontr { get; set; }

    public int mm_codcena { get; set; }

    [Unicode(false)]
    public string? mm_note { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mm_ultagg { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mm_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime mm_datfin { get; set; }

    public int mm_pmtaskid { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_pmsalcon { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_pmqtadis { get; set; }

    [Column(TypeName = "money")]
    public decimal mm_pmvaldis { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_tiporiga { get; set; } = null!;

    public short mm_contropac { get; set; }

    public int mm_contoconac { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mm_actipo { get; set; }

    public short mm_acanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? mm_acserie { get; set; }

    public int mm_acnum { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipoinp { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string mm_desint { get; set; } = null!;

    [Column(TypeName = "numeric(1, 1)")]
    public decimal mm_colli { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal mm_prezvalc { get; set; }

    public int mm_perqta { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal mm_scont4 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal mm_scont5 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal mm_scont6 { get; set; }

    [Column(TypeName = "numeric(1, 1)")]
    public decimal mm_scontp { get; set; }
}
