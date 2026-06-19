using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_listini
{
    [StringLength(50)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_gesvar { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ar_prevar { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int lc_progr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string lc_codart { get; set; } = null!;

    public short lc_codlavo { get; set; }

    public int lc_conto { get; set; }

    public short lc_codvalu { get; set; }

    public short lc_codtpro { get; set; }

    public short lc_listino { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime lc_datagg { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string lc_tipo { get; set; } = null!;

    [Column(TypeName = "decimal(24, 6)")]
    public decimal lc_prezzo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime lc_datscad { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lc_daquant { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lc_aquant { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal lc_perqta { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string lc_unmis { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? lc_note { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string lc_netto { get; set; } = null!;

    public short lc_fase { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime lc_ultagg { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string lc_codcas { get; set; } = null!;

    public int lc_coddest { get; set; }
}
