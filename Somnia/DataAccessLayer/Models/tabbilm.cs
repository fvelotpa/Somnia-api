using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco bilanci memorizzati per ditta
/// </summary>
[PrimaryKey("tb_codbilm", "codditt")]
[Table("tabbilm")]
public partial class tabbilm
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. id.bilancio memorizzato
    /// </summary>
    [Key]
    public short tb_codbilm { get; set; }

    /// <summary>
    /// descrizione della lista
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desbilm { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tb_bilmnote { get; set; }

    /// <summary>
    /// data compilazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtcomp { get; set; }

    /// <summary>
    /// data inzio periodo elaborazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datini { get; set; }

    /// <summary>
    /// data fine periodo eleborazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datfin { get; set; }

    /// <summary>
    /// per usi futuri
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_dummy { get; set; }
}
