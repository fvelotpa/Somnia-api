using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "Codatt")]
public partial class ZRD_CRM_Attivitum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int Codatt { get; set; }

    public int codlead { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? oggetto { get; set; }

    public short? codtipo { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? doccollegato { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? statusatt { get; set; }

    [Column(TypeName = "text")]
    public string? noteatt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ultagg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utegruAtt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dataes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? oraes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tempes { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? luogo { get; set; }

    public int? esito { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? invemail { get; set; }

    public int? idcodattcol { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string statoOp { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string UltputeOp { get; set; } = null!;

    public int? CbStatoLead { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? agenteCol { get; set; }

    public int? CodAge { get; set; }
}
