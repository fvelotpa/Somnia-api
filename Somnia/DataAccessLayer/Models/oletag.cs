using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ta_codtipt", "ta_ncampo")]
[Table("oletag")]
public partial class oletag
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ta_codtipt { get; set; } = null!;

    [Key]
    public short ta_ncampo { get; set; }

    /// <summary>
    /// Descrizione tag
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ta_descamp { get; set; }

    /// <summary>
    /// Tipo campo
    /// </summary>
    public short ta_tipcamp { get; set; }

    /// <summary>
    /// Campo gestito in lingua
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ta_gestling { get; set; } = null!;

    /// <summary>
    /// Valore di default
    /// </summary>
    [Unicode(false)]
    public string? ta_default { get; set; }

    /// <summary>
    /// Tag proposto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ta_proposto { get; set; } = null!;
}
