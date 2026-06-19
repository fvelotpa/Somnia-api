using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Magazzino di carico articolo
/// </summary>
[PrimaryKey("codditt", "ac_codart", "ac_fase", "ac_codcent", "ac_codartp", "ac_fasep")]
[Table("artmagcar")]
public partial class artmagcar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ac_codart { get; set; } = null!;

    /// <summary>
    /// Fase articolo
    /// </summary>
    [Key]
    public short ac_fase { get; set; }

    /// <summary>
    /// cod. centro di lavoro
    /// </summary>
    [Key]
    public short ac_codcent { get; set; }

    /// <summary>
    /// Magazzino di carico
    /// </summary>
    public short ac_codmaga { get; set; }

    /// <summary>
    /// Codice Articolo padre
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ac_codartp { get; set; } = null!;

    /// <summary>
    /// fase articolo padre
    /// </summary>
    [Key]
    public short ac_fasep { get; set; }
}
