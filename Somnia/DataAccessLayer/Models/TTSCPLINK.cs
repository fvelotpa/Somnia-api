using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "scl_tiporkpr", "scl_progrpr", "scl_rigapr", "scl_tiporksu", "scl_progrsu", "scl_rigasu", "codditt")]
[Table("TTSCPLINK")]
public partial class TTSCPLINK
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo record:  S=schema di prev
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string scl_tiporkpr { get; set; } = null!;

    /// <summary>
    /// schema predecessore
    /// </summary>
    [Key]
    public int scl_progrpr { get; set; }

    /// <summary>
    /// riga schema  predecessore
    /// </summary>
    [Key]
    public int scl_rigapr { get; set; }

    /// <summary>
    /// Tipo record:  S=schema di prev
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string scl_tiporksu { get; set; } = null!;

    /// <summary>
    /// schema successore
    /// </summary>
    [Key]
    public int scl_progrsu { get; set; }

    /// <summary>
    /// riga schema successore
    /// </summary>
    [Key]
    public int scl_rigasu { get; set; }

    /// <summary>
    /// tempo di ritardo (formato HH,CCCCC )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scl_ritardo { get; set; }

    /// <summary>
    /// Relaz. col  task successore
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string scl_relsucc { get; set; } = null!;
}
