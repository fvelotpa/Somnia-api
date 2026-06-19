using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "sm_tipork", "sm_anno", "sm_serie", "sm_numdoc", "sm_riga")]
[Table("TTFESCOMAGG")]
public partial class TTFESCOMAGG
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short sm_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string sm_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int sm_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int sm_riga { get; set; }

    /// <summary>
    /// 2.1.1.8.1   &lt;Tipo&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? sm_tipo { get; set; }

    /// <summary>
    /// 2.1.1.8.2   &lt;Percentuale&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sm_perc { get; set; }

    /// <summary>
    /// 2.1.1.8.3   &lt;Importo&gt;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sm_importo { get; set; }
}
