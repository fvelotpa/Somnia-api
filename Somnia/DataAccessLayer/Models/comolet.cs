using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "vt_codtipt", "vt_ncampo", "vt_item")]
[Table("comolet")]
public partial class comolet
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tabellatipo tasks
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string vt_codtipt { get; set; } = null!;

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
}
