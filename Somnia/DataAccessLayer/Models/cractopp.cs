using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Attività crm per operatore (prev e eseguiti)
/// </summary>
[PrimaryKey("cap_codcrac", "cap_opcrmincpr", "codditt")]
[Table("cractopp")]
[Index("codditt", Name = "cractopp_keysec")]
public partial class cractopp
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) attività
    /// </summary>
    [Key]
    public int cap_codcrac { get; set; }

    /// <summary>
    /// nome operatore che deve eseguire (previsto)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string cap_opcrmincpr { get; set; } = null!;

    /// <summary>
    /// Stato : D=da eseguire ,  E=eseguito/chiuso A=non eseguito, togli da agenda
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cap_status { get; set; } = null!;

    /// <summary>
    /// data eseguito
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cap_dataes { get; set; }

    /// <summary>
    /// ora eseguito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cap_oraes { get; set; }

    /// <summary>
    /// tempo eseguito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cap_tempes { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? cap_note { get; set; }
}
