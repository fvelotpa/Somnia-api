using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Moduli associati alla ditta
/// </summary>
[PrimaryKey("codditt", "am_modulo")]
[Table("anazmod")]
public partial class anazmod
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// modulo di procedura (1-60)
    /// </summary>
    [Key]
    public short am_modulo { get; set; }

    /// <summary>
    /// Abilitato S/N, sempre N per disabilitare!
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string am_abilit { get; set; } = null!;

    /// <summary>
    /// descrizione/denominazione 1
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? am_aliasditta { get; set; }

    /// <summary>
    /// pwd (non gestita)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? am_pwd { get; set; }

    [ForeignKey("codditt")]
    [InverseProperty("anazmods")]
    public virtual tabanaz coddittNavigation { get; set; } = null!;
}
