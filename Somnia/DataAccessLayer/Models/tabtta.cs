using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tipi tasks
/// </summary>
[PrimaryKey("tb_codttas", "codditt")]
public partial class tabtta
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tipo task
    /// </summary>
    [Key]
    public short tb_codttas { get; set; }

    /// <summary>
    /// Descr tipo task
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_desttas { get; set; } = null!;

    /// <summary>
    /// Descr data 1
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desdata1 { get; set; } = null!;

    /// <summary>
    /// Descr data 2
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desdata2 { get; set; } = null!;

    /// <summary>
    /// Descr data 3
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desdata3 { get; set; } = null!;

    /// <summary>
    /// Descr data 4
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desdata4 { get; set; } = null!;

    /// <summary>
    /// Descr data 5
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desdata5 { get; set; } = null!;

    /// <summary>
    /// Descr stato 1
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desstato1 { get; set; } = null!;

    /// <summary>
    /// Descr stato 2
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desstato2 { get; set; } = null!;

    /// <summary>
    /// Descr stato 3
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desstato3 { get; set; } = null!;

    /// <summary>
    /// Descr stato 4
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desstato4 { get; set; } = null!;

    /// <summary>
    /// Descr stato 5
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desstato5 { get; set; } = null!;

    /// <summary>
    /// Descr stato 6
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desstato6 { get; set; } = null!;

    /// <summary>
    /// Descr data deadline
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desdeadl { get; set; } = null!;

    /// <summary>
    /// Descr data start
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desstart { get; set; } = null!;

    /// <summary>
    /// Descr data finish
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_desfinish { get; set; } = null!;

    [InverseProperty("tabtta")]
    public virtual ICollection<camtta> camtta { get; set; } = new List<camtta>();

    [InverseProperty("tabtta")]
    public virtual ICollection<task> tasks { get; set; } = new List<task>();
}
