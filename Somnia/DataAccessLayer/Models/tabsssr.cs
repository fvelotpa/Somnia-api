using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sottorelease prodotti (SS)
/// </summary>
[PrimaryKey("tb_codsspr", "tb_codssre", "tb_codsssr", "codditt")]
[Table("tabsssr")]
public partial class tabsssr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. prodotto (Business , Busnet )
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string tb_codsspr { get; set; } = null!;

    /// <summary>
    /// id release (es. 14.00 , N2009, ecc)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codssre { get; set; } = null!;

    /// <summary>
    /// id sottorelease (es. SP1 )
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codsssr { get; set; } = null!;

    /// <summary>
    /// Data e ora label in VSS
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtoralabss { get; set; }

    /// <summary>
    /// Data pubblicazione (solo data)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtpubb { get; set; }
}
