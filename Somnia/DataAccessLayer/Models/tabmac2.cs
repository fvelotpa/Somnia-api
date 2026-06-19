using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Mastri Contabilita&apos; analitica
/// </summary>
[PrimaryKey("tb_codpcca", "tb_codmac2")]
[Table("tabmac2")]
public partial class tabmac2
{
    /// <summary>
    /// cod. p.dei conti di CA
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcca { get; set; } = null!;

    /// <summary>
    /// Codice Mastro CA
    /// </summary>
    [Key]
    public int tb_codmac2 { get; set; }

    /// <summary>
    /// Descrizione Mastro CA
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmac2 { get; set; }

    /// <summary>
    /// Classe di Contabilita&apos; CA
    /// </summary>
    public short tb_clasmaca { get; set; }

    /// <summary>
    /// Segno normale (dare/avere)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_darave { get; set; } = null!;
}
