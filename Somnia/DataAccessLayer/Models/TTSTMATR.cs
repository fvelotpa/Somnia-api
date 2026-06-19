using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codart", "tt_magaz", "tt_matric", "tt_aammgg", "tt_tipork", "tt_anno", "tt_serie", "tt_numdoc", "tt_riga")]
[Table("TTSTMATR")]
public partial class TTSTMATR
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    [Key]
    public short tt_magaz { get; set; }

    [Key]
    [StringLength(255)]
    [Unicode(false)]
    public string tt_matric { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tt_aammgg { get; set; }

    public short tt_causale { get; set; }

    public int tt_conto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_riferim { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipork { get; set; } = null!;

    [Key]
    public short tt_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tt_serie { get; set; } = null!;

    [Key]
    public int tt_numdoc { get; set; }

    [Key]
    public int tt_riga { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_prezzo { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_valore { get; set; }

    public short tt_carscar { get; set; }

    /// <summary>
    /// (0 se scarico, tt_quant se carico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtacar { get; set; }

    /// <summary>
    /// (0 se scarico, tt_valore se carico)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_valcar { get; set; }

    /// <summary>
    /// (dovrebbe essere in chiave...)
    /// </summary>
    public short tt_fase { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tt_unmis { get; set; }

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tt_serial { get; set; }
}
