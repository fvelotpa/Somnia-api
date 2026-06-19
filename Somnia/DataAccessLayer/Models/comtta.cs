using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori combo tipo tasks
/// </summary>
[PrimaryKey("vt_codttas", "vt_ncampo", "vt_item", "codditt")]
public partial class comtta
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tabellatipo tasks
    /// </summary>
    [Key]
    public short vt_codttas { get; set; }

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
    [StringLength(1)]
    [Unicode(false)]
    public string vt_valore { get; set; } = null!;

    /// <summary>
    /// Descr. del valore
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string vt_desval { get; set; } = null!;

    [ForeignKey("vt_codttas, vt_ncampo, codditt")]
    [InverseProperty("comtta")]
    public virtual camtta camtta { get; set; } = null!;
}
