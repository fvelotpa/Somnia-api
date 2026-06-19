using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "br_codcena", "br_commeca", "br_codcfam", "br_codart", "codditt")]
[Table("TTBASERIP")]
public partial class TTBASERIP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// centro destinaz
    /// </summary>
    [Key]
    public short br_codcena { get; set; }

    /// <summary>
    /// cod. commessa destinaz
    /// </summary>
    [Key]
    public int br_commeca { get; set; }

    /// <summary>
    /// famiglia/linea destinaz
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string br_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. art. destinazione
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string br_codart { get; set; } = null!;

    /// <summary>
    /// importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal br_importo { get; set; }

    /// <summary>
    /// quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal br_quant { get; set; }

    /// <summary>
    /// coefficente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal br_coeff { get; set; }
}
