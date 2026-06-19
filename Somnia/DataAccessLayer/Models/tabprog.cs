using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progetti (PM)
/// </summary>
[PrimaryKey("tb_codprog", "codditt")]
[Table("tabprog")]
public partial class tabprog
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. progetto
    /// </summary>
    [Key]
    public int tb_codprog { get; set; }

    /// <summary>
    /// Descr. progetto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desprog { get; set; } = null!;

    /// <summary>
    /// Descrizione  (2 parte)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desprog2 { get; set; }

    /// <summary>
    /// Cod. Cliente
    /// </summary>
    public int tb_contocli { get; set; }

    /// <summary>
    /// Data apertura commessa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtaper { get; set; }

    /// <summary>
    /// Data Chiusura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtchiu { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_pnote { get; set; }
}
