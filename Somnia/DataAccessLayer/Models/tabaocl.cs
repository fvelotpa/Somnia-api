using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione oggetti OLE
/// </summary>
[PrimaryKey("codditt", "tb_codaocl")]
[Table("tabaocl")]
public partial class tabaocl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. classificazione oggetto ole
    /// </summary>
    [Key]
    public short tb_codaocl { get; set; }

    /// <summary>
    /// Descrizione classificazione oggetto ole
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desaocl { get; set; }
}
