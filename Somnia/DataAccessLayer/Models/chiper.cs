using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiavi person. Configuratore
/// </summary>
[PrimaryKey("cp_codchia", "cp_valchia", "codditt")]
public partial class chiper
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. chiave
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cp_codchia { get; set; } = null!;

    /// <summary>
    /// val. chiave
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cp_valchia { get; set; } = null!;

    /// <summary>
    /// Descr. val chiave
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? cp_desvalchia { get; set; }

    [ForeignKey("cp_codchia, codditt")]
    [InverseProperty("chipers")]
    public virtual tabchium tabchium { get; set; } = null!;
}
