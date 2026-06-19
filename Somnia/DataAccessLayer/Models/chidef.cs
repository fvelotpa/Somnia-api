using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiavi di default configuratore
/// </summary>
[PrimaryKey("cd_codconf", "cd_codchia", "cd_valchia", "codditt")]
[Table("chidef")]
public partial class chidef
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. configuratore
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cd_codconf { get; set; } = null!;

    /// <summary>
    /// Cod. chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cd_codchia { get; set; } = null!;

    /// <summary>
    /// valore chiave di percorso
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cd_valchia { get; set; } = null!;

    [ForeignKey("cd_codconf, codditt")]
    [InverseProperty("chidefs")]
    public virtual tabconf tabconf { get; set; } = null!;
}
