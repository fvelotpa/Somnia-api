using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiavi della composizione
/// </summary>
[PrimaryKey("cch_codart", "cch_codchia", "cch_valchia", "codditt")]
[Table("compchi")]
public partial class compchi
{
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
    [StringLength(4)]
    [Unicode(false)]
    public string cch_codchia { get; set; } = null!;

    /// <summary>
    /// Valore chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cch_valchia { get; set; } = null!;

    [ForeignKey("cch_codart, codditt")]
    [InverseProperty("compchis")]
    public virtual composiz composiz { get; set; } = null!;
}
