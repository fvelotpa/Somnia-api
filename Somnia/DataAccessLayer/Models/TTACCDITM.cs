using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "opdi_opnome", "opdi_modulo", "instid")]
[Table("TTACCDITM")]
public partial class TTACCDITM
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Nome utente
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string opdi_opnome { get; set; } = null!;

    /// <summary>
    /// modulo (identifdicativo)
    /// </summary>
    [Key]
    public short opdi_modulo { get; set; }

    /// <summary>
    /// Abilitato S/N, sempre N per disabilitare!
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string opdi_abilit { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? opdi_desmodulo { get; set; }
}
