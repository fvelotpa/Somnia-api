using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gruppi di contabilità
/// </summary>
[PrimaryKey("tb_codpcon", "tb_codgruc")]
[Table("tabgruc")]
public partial class tabgruc
{
    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    /// <summary>
    /// Cod. Gruppo Contabilità
    /// </summary>
    [Key]
    public short tb_codgruc { get; set; }

    /// <summary>
    /// Descrizione Gruppo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desgruc { get; set; }

    /// <summary>
    /// Sezione di Bilancio
    /// </summary>
    public short tb_sezbil { get; set; }

    [InverseProperty("tabgruc")]
    public virtual ICollection<tabcla> tabclas { get; set; } = new List<tabcla>();

    [ForeignKey("tb_codpcon")]
    [InverseProperty("tabgrucs")]
    public virtual tabpcon tb_codpconNavigation { get; set; } = null!;
}
