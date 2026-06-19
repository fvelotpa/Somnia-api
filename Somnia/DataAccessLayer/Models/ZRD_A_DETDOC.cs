using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tipork", "serie", "numdoc", "anno", "riga")]
[Table("ZRD_A_DETDOC")]
public partial class ZRD_A_DETDOC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(2)]
    public string tipork { get; set; } = null!;

    [Key]
    [StringLength(2)]
    public string serie { get; set; } = null!;

    [Key]
    public int numdoc { get; set; }

    [Key]
    public int anno { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime datdoc { get; set; }

    [Key]
    public int riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string codart_T { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? codart { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? descart { get; set; }

    [StringLength(2)]
    public string? unmis { get; set; }

    public double? Qta { get; set; }

    public int? DaMag { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? sc_codditt { get; set; }

    [StringLength(1)]
    public string? sc_tipork { get; set; }

    [StringLength(1)]
    public string? sc_sserie { get; set; }

    public int? sc_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? sc_datdoc { get; set; }
}
