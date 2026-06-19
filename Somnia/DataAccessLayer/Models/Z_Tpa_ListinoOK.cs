using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_Tpa_ListinoOK")]
public partial class Z_Tpa_ListinoOK
{
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [StringLength(20)]
    public string lc_codart { get; set; } = null!;

    public int lc_listino { get; set; }

    public double? lc_prezzo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? lc_datscad { get; set; }

    [StringLength(2)]
    public string? lc_unmis { get; set; }

    public int? ar_perqta { get; set; }

    public double? PrezzoU { get; set; }

    public short? Codlavo { get; set; }

    [StringLength(20)]
    public string? utente { get; set; }
}
