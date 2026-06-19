using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ripartiz. costi di conto ca per centro linea
/// </summary>
[PrimaryKey("acc_conto", "acc_codcena", "acc_codcfam", "codditt")]
[Table("anacace")]
public partial class anacace
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// conto di ca
    /// </summary>
    [Key]
    public int acc_conto { get; set; }

    /// <summary>
    /// centro
    /// </summary>
    [Key]
    public short acc_codcena { get; set; }

    /// <summary>
    /// linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string acc_codcfam { get; set; } = null!;

    /// <summary>
    /// percentuale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal acc_perc { get; set; }
}
