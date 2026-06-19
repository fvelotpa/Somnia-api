using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tmt_tipork", "tmt_anno", "tmt_serie", "tmt_numdoc", "tmt_numcollo", "codditt")]
[Table("TTSTCO")]
public partial class TTSTCO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tmt_tipork { get; set; } = null!;

    [Key]
    public short tmt_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tmt_serie { get; set; } = null!;

    [Key]
    public int tmt_numdoc { get; set; }

    [Key]
    public short tmt_numcollo { get; set; }

    public int tmt_conto { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tmt_datdoc { get; set; }

    public short tmt_totcolli { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tmt_descr1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tmt_descr2 { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? tmt_indir { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tmt_cap { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tmt_citta { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? tmt_prov { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? tmt_desvet1 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? tmt_desvet2 { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tmt_desporto { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tmt_peso { get; set; }

    [Column(TypeName = "money")]
    public decimal tmt_totdoc { get; set; }

    public short tmt_tippaga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tmt_stpeso { get; set; }

    /// <summary>
    /// Stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tmt_stato { get; set; }
}
