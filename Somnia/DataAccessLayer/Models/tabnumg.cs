using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Numerazioni (globali)
/// </summary>
[PrimaryKey("tb_numtipog", "tb_numserieg", "tb_numcodlg")]
[Table("tabnumg")]
public partial class tabnumg
{
    /// <summary>
    /// Tipo numerazione
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_numtipog { get; set; } = null!;

    /// <summary>
    /// Serie/alfa numerazione
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tb_numserieg { get; set; } = null!;

    /// <summary>
    /// Tipo num. di numerazione/anno
    /// </summary>
    [Key]
    public int tb_numcodlg { get; set; }

    /// <summary>
    /// Numero Progressivo (=ultimo numero utilizzato)
    /// </summary>
    public int tb_numprogg { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_note { get; set; }
}
