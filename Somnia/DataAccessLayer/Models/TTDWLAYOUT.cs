using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "dl_coddwim", "dl_progr")]
[Table("TTDWLAYOUT")]
public partial class TTDWLAYOUT
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. tipo analisi
    /// </summary>
    [Key]
    public short dl_coddwim { get; set; }

    /// <summary>
    /// n. progr. di campo
    /// </summary>
    [Key]
    public short dl_progr { get; set; }

    /// <summary>
    /// tipo oggetto
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string dl_tipoogg { get; set; } = null!;

    /// <summary>
    /// nome oggetto
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string dl_nomeogg { get; set; } = null!;

    /// <summary>
    /// nome proprietà
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string dl_nomeprop { get; set; } = null!;

    /// <summary>
    /// valore proprietà
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string dl_valprop { get; set; } = null!;
}
