using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Raggruppamenti Clienti/Fornitori/leads
/// </summary>
[PrimaryKey("tb_codragg", "codditt")]
[Table("tabragg")]
public partial class tabragg
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice raggruppamento
    /// </summary>
    [Key]
    public short tb_codragg { get; set; }

    /// <summary>
    /// Descrizione raggrupp.
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desragg { get; set; }

    /// <summary>
    /// tipo &apos;C=solo cli/forn L=lead ( non usato : E=emtrambi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocle { get; set; } = null!;
}
