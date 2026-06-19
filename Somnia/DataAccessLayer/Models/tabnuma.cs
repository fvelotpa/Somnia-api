using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Numerazioni
/// </summary>
[PrimaryKey("tb_numtipo", "tb_numserie", "tb_numcodl", "codditt")]
[Table("tabnuma")]
public partial class tabnuma
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo numerazione
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_numtipo { get; set; } = null!;

    /// <summary>
    /// Serie/alfa numerazione
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tb_numserie { get; set; } = null!;

    /// <summary>
    /// Tipo num. di numerazione/anno
    /// </summary>
    [Key]
    public int tb_numcodl { get; set; }

    /// <summary>
    /// Numero Progressivo (=ultimo numero utilizzato)
    /// </summary>
    public int tb_numprog { get; set; }

    public int tb_numprog2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tb_numdata { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tb_numdata2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tb_numflag { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tb_numflag2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_numval { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_numval2 { get; set; }

    /// <summary>
    /// Alfa protocollo (per documenti di acquisto)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_alfpro { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    public short tb_codstab { get; set; }
}
