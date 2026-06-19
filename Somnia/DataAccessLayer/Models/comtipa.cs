using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori combo tipo articoli
/// </summary>
[PrimaryKey("vt_codtipa", "vt_ncampo", "vt_item", "codditt")]
[Table("comtipa")]
public partial class comtipa
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tabellatipo tasks
    /// </summary>
    [Key]
    public short vt_codtipa { get; set; }

    /// <summary>
    /// Indice del combo
    /// </summary>
    [Key]
    public short vt_ncampo { get; set; }

    /// <summary>
    /// indice del valore
    /// </summary>
    [Key]
    public short vt_item { get; set; }

    /// <summary>
    /// Valore da memorizzare
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string vt_valore { get; set; } = null!;

    /// <summary>
    /// Descr. del valore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string vt_desval { get; set; } = null!;

    /// <summary>
    /// cod. lingua (tabling di arcproc)
    /// </summary>
    public short vt_codling { get; set; }

    [ForeignKey("vt_codtipa, vt_ncampo, codditt")]
    [InverseProperty("comtipas")]
    public virtual camtipa camtipa { get; set; } = null!;
}
