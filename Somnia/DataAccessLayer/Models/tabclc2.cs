using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classi di Contabilita&apos; analitica
/// </summary>
[PrimaryKey("tb_codpcca", "tb_codclc2")]
[Table("tabclc2")]
public partial class tabclc2
{
    /// <summary>
    /// cod. p.dei conti di CA
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcca { get; set; } = null!;

    /// <summary>
    /// Codice Classe
    /// </summary>
    [Key]
    public short tb_codclc2 { get; set; }

    /// <summary>
    /// Descrizione Classe
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desclc2 { get; set; }

    /// <summary>
    /// Identif. gruppo  - &gt; tabgru2
    /// </summary>
    public short tb_gruclca { get; set; }
}
