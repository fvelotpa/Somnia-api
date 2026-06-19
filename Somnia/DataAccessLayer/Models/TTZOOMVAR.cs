using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codvar", "codditt")]
[Table("TTZOOMVAR")]
public partial class TTZOOMVAR
{
    /// <summary>
    /// cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// instid
    /// </summary>
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. variabile (alfanumerico)
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string tt_codvar { get; set; } = null!;

    /// <summary>
    /// descr. variabile
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tt_desvar { get; set; } = null!;

    /// <summary>
    /// tipo di dato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipodato { get; set; } = null!;

    /// <summary>
    /// sola lettura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_readonly { get; set; } = null!;
}
