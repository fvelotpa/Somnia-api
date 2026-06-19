using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDT", "tipork", "anno", "serie", "numord", "riga", "RigaImp", "codditt")]
[Table("ZRD_P_MovListaImp")]
public partial class ZRD_P_MovListaImp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDT { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tipork { get; set; } = null!;

    [Key]
    public int anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string serie { get; set; } = null!;

    [Key]
    public int numord { get; set; }

    [Key]
    public int riga { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codartPadre { get; set; }

    public double? Qta_Res_Padre { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? mo_datcons { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipork_Imp { get; set; }

    public int? MagaImp { get; set; }

    [Key]
    public int RigaImp { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? mo_codart { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? mo_descr { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Ubicazione { get; set; }

    public double? ap_esist { get; set; }

    public double? QtaImp { get; set; }

    public double? QtaImpEvaso { get; set; }

    public double? FabTras { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataElab { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Utente { get; set; }

    public double? Disponibile { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Note { get; set; }
}
