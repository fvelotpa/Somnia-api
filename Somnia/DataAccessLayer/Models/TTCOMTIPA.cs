using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "vt_codtipa", "vt_ncampo", "vt_item", "codditt")]
[Table("TTCOMTIPA")]
public partial class TTCOMTIPA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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

    [StringLength(30)]
    [Unicode(false)]
    public string? vt_desling { get; set; }
}
