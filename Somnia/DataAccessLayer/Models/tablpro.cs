using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco Liste di produzione
/// </summary>
[PrimaryKey("tb_codlpro", "codditt")]
[Table("tablpro")]
public partial class tablpro
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. id. lista di prod
    /// </summary>
    [Key]
    public short tb_codlpro { get; set; }

    /// <summary>
    /// descrizone della lista
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_deslpro { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_lpronote { get; set; }

    /// <summary>
    /// data compilazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtcompil { get; set; }

    /// <summary>
    /// Cod. Tipo lista
    /// </summary>
    public short tb_codtili { get; set; }

    /// <summary>
    /// Data inzio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtinval { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtfival { get; set; }

    /// <summary>
    /// integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_integr { get; set; } = null!;
}
