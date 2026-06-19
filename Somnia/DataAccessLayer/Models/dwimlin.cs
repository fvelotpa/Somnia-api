using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi analisi (DWH, impostazioni) (tabdwim) in lingua
/// </summary>
[PrimaryKey("codditt", "tb_coddwim", "tb_codling")]
[Table("dwimlin")]
public partial class dwimlin
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo analisi (datawarehouse impostazioni) - PK tabdwim
    /// </summary>
    [Key]
    public short tb_coddwim { get; set; }

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public short tb_codling { get; set; }

    /// <summary>
    /// Descrizione tipo analisi
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_desdwim { get; set; } = null!;
}
