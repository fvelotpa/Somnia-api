using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gruppi di contabilità
/// </summary>
[PrimaryKey("tb_codpcca", "tb_codgru2")]
[Table("tabgru2")]
public partial class tabgru2
{
    /// <summary>
    /// cod. p.dei conti di CA
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcca { get; set; } = null!;

    /// <summary>
    /// Cod. Gruppo Contabilità
    /// </summary>
    [Key]
    public short tb_codgru2 { get; set; }

    /// <summary>
    /// Descrizione Gruppo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desgru2 { get; set; }

    /// <summary>
    /// Sezione di Bilancio (1 =patrimoniale 2 = economico)
    /// </summary>
    public short tb_sezbil { get; set; }
}
