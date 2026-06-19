using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "lin_commepr", "lin_taskidpr", "lin_commesu", "lin_taskidsu", "codditt")]
[Table("TTTASLINK")]
public partial class TTTASLINK
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// commessa predecessore
    /// </summary>
    [Key]
    public int lin_commepr { get; set; }

    /// <summary>
    /// task id predecessore
    /// </summary>
    [Key]
    public int lin_taskidpr { get; set; }

    /// <summary>
    /// commessa successore
    /// </summary>
    [Key]
    public int lin_commesu { get; set; }

    /// <summary>
    /// task id successore
    /// </summary>
    [Key]
    public int lin_taskidsu { get; set; }

    /// <summary>
    /// tempo di ritardo (formato HH,CCCCC )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lin_ritardo { get; set; }

    /// <summary>
    /// Relaz. col  task successore
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string lin_relsucc { get; set; } = null!;
}
