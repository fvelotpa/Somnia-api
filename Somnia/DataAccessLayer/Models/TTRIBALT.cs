using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "st_codcena", "st_mastro", "st_conto", "st_contoorig", "codditt")]
[Table("TTRIBALT")]
public partial class TTRIBALT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// centro origine
    /// </summary>
    [Key]
    public short st_codcena { get; set; }

    [Key]
    public int st_mastro { get; set; }

    /// <summary>
    /// conto originario di costo
    /// </summary>
    [Key]
    public int st_conto { get; set; }

    /// <summary>
    /// conto orig del conto origine
    /// </summary>
    [Key]
    public int st_contoorig { get; set; }

    /// <summary>
    /// importo da budget
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_importop { get; set; }

    /// <summary>
    /// importo consuntivo da movimenti (priana+movmag)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal st_importoc { get; set; }

    /// <summary>
    /// origine (da budget)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string st_origine { get; set; } = null!;

    /// <summary>
    /// avere /dare (da budget) A=ricavo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string st_darave { get; set; } = null!;
}
