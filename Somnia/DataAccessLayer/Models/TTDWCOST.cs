using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "tt_codart", "tt_anno", "tt_mese", "tt_giorno", "tt_fase", "tt_lotto", "tt_commeca", "tt_ubicaz")]
[Table("TTDWCOST")]
[Index("tt_codart", Name = "TTDWCOST_keysec")]
public partial class TTDWCOST
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short tt_anno { get; set; }

    /// <summary>
    /// mese
    /// </summary>
    [Key]
    public short tt_mese { get; set; }

    /// <summary>
    /// giorno
    /// </summary>
    [Key]
    public short tt_giorno { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short tt_fase { get; set; }

    /// <summary>
    /// costo unitario (in base opzione di registro : M=medio, U=ultimo, S=standard)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_costoun { get; set; }

    /// <summary>
    /// Data movimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tt_datmov { get; set; }

    /// <summary>
    /// Lotto
    /// </summary>
    [Key]
    public int tt_lotto { get; set; }

    /// <summary>
    /// Commessa (CA)
    /// </summary>
    [Key]
    public int tt_commeca { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string tt_ubicaz { get; set; } = null!;
}
