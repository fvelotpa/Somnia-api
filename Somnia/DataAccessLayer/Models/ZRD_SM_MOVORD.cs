using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "ID", "IDT", "IDC")]
[Table("ZRD_SM_MOVORD")]
public partial class ZRD_SM_MOVORD
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int ID { get; set; }

    [Key]
    public int IDT { get; set; }

    [Key]
    public int IDC { get; set; }

    public int? Riga { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_tipork { get; set; }

    public int? mo_anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_serie { get; set; }

    public int? mo_numord { get; set; }

    public int? mo_riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mo_codart { get; set; }

    [StringLength(255)]
    public string? mo_descr { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? mo_datcons { get; set; }

    public int? mo_magaz { get; set; }

    public int? mo_magaz2 { get; set; }

    public double? mo_quant { get; set; }

    public double? mo_quaeva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_flevas { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_tiporkor { get; set; }

    public int? mo_annoor { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? mo_serieor { get; set; }

    public int? mo_numordor { get; set; }

    public int? mo_rigaor { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mo_disbasP { get; set; }

    public int? ar_forn { get; set; }

    public int? ko_magaz { get; set; }
}
