using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class Listini_attuali_new
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string lc_codart { get; set; } = null!;

    public short lc_listino { get; set; }

    [Column(TypeName = "money")]
    public decimal lc_prezzo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime lc_datscad { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string lc_unmis { get; set; } = null!;

    public double? ar_perqta { get; set; }

    public double? PrezzoU { get; set; }

    public short lc_codlavo { get; set; }

    public int lc_conto { get; set; }

    public short lc_codtpro { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string lc_tipo { get; set; } = null!;

    public double lc_daquant { get; set; }

    public double lc_aquant { get; set; }
}
