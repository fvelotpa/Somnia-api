using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valute Estere
/// </summary>
[Table("tabvalu")]
public partial class tabvalu
{
    /// <summary>
    /// Cod. valuta
    /// </summary>
    [Key]
    public short tb_codvalu { get; set; }

    /// <summary>
    /// Sigla valuta (ES USD)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? tb_desvalu { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_cambvalu { get; set; }

    /// <summary>
    /// Descrizione valuta (es Dollaro USA)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_nomvalu { get; set; }

    /// <summary>
    /// Cambio con euro
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_cambeuro { get; set; }

    /// <summary>
    /// valuta UE (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ue { get; set; } = null!;

    /// <summary>
    /// N. decimali (solo per valute &lt;&gt; 99 e &lt;&gt;100)
    /// </summary>
    public short tb_ndec { get; set; }

    /// <summary>
    /// Dividi (D) o Moltipl. (M)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_moltdiv { get; set; } = null!;

    /// <summary>
    /// molt.  del cambio (per es. per lire turche)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perqtav { get; set; }

    /// <summary>
    /// Cambio mensile (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cambmens { get; set; } = null!;

    /// <summary>
    /// Cambio fisso da utilizzare nelle vendite con retail nuovo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_cambvenret { get; set; }

    [InverseProperty("wx_codvaluNavigation")]
    public virtual ICollection<cambi> cambis { get; set; } = new List<cambi>();
}
