using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Insiemi Configuratore
/// </summary>
[PrimaryKey("in_codconf", "in_codchip", "codditt")]
[Table("insiemp")]
public partial class insiemp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. art. indefinito
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string in_codconf { get; set; } = null!;

    /// <summary>
    /// cod. chiave percorso
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string in_codchip { get; set; } = null!;

    /// <summary>
    /// riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal in_riga { get; set; }

    [ForeignKey("in_codconf, codditt")]
    [InverseProperty("insiemps")]
    public virtual artconp artconp { get; set; } = null!;
}
