using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_anno", "tb_periodicita", "tb_periodo", "tb_siglaiso", "tb_aliqoss", "tb_iosspaeorig")]
[Table("tabioss")]
public partial class tabioss
{
    /// <summary>
    /// cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Periodicità (Mese/Trimestre)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_periodicita { get; set; } = null!;

    /// <summary>
    /// Periodo (1-12 per mese, 3-9 per trimestre)
    /// </summary>
    [Key]
    public short tb_periodo { get; set; }

    /// <summary>
    /// Stato estero
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_codstat { get; set; } = null!;

    /// <summary>
    /// Sigla ISO
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tb_siglaiso { get; set; } = null!;

    /// <summary>
    /// Aliquota estera (OSS/IOSS)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqoss { get; set; }

    /// <summary>
    /// Valore imponibile estero (OSS/IOSS)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? tb_imponiboss { get; set; }

    /// <summary>
    /// Valore imposta (OSS/IOSS)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? tb_imposta { get; set; }

    /// <summary>
    /// Paese di origine (OSS/IOSS)
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_iosspaeorig { get; set; } = null!;
}
