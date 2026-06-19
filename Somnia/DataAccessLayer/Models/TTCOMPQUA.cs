using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "vt_codpqua", "vt_ncampo", "vt_item", "codditt")]
[Table("TTCOMPQUA")]
public partial class TTCOMPQUA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. tabella parametri aualità lotto (=sottogruppo merc)
    /// </summary>
    [Key]
    public short vt_codpqua { get; set; }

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
}
