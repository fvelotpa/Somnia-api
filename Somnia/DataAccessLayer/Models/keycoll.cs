using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella collegamento collaudi/righe doc. mag.
/// </summary>
[PrimaryKey("cm_annocoll", "cm_progrcoll", "cm_tipork", "cm_anno", "cm_serie", "cm_numdoc", "cm_riga", "cm_rigaa", "cm_fase", "codditt")]
[Table("keycoll")]
public partial class keycoll
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno collaudo
    /// </summary>
    [Key]
    public short cm_annocoll { get; set; }

    /// <summary>
    /// N. id. collaudo
    /// </summary>
    [Key]
    public int cm_progrcoll { get; set; }

    /// <summary>
    /// tipo rk
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string cm_tipork { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short cm_anno { get; set; }

    /// <summary>
    /// serie docum.
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string cm_serie { get; set; } = null!;

    /// <summary>
    /// n. doc. di lav.
    /// </summary>
    [Key]
    public int cm_numdoc { get; set; }

    /// <summary>
    /// riga movmag (o zero se agg. solo a testmag)
    /// </summary>
    [Key]
    public int cm_riga { get; set; }

    /// <summary>
    /// riga progressivo
    /// </summary>
    [Key]
    public int cm_rigaa { get; set; }

    /// <summary>
    /// Fase (per tipi H)
    /// </summary>
    [Key]
    public short cm_fase { get; set; }

    /// <summary>
    /// Doc. primario di partenza del collaudo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cm_primario { get; set; } = null!;
}
