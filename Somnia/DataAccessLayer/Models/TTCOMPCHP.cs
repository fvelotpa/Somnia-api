using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "cch_codart", "cch_codchip")]
[Table("TTCOMPCHP")]
public partial class TTCOMPCHP
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. articolo configurato
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string cch_codart { get; set; } = null!;

    /// <summary>
    /// Cod. chiave di percorso
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string cch_codchip { get; set; } = null!;

    /// <summary>
    /// riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cch_riga { get; set; }

    /// <summary>
    /// Valore chiave di percorso
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string cch_valchip { get; set; } = null!;

    /// <summary>
    /// Quantità (per scelte che usano qta, else 1)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cch_valqta { get; set; }

    /// <summary>
    /// descr. chiave percorso -&gt;TABCHIP
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? cch_deschip { get; set; }

    /// <summary>
    /// descr. valore chiave  -&gt;COMPCHP
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? cch_desval { get; set; }
}
