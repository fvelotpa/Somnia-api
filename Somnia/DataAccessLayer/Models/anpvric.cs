using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Colleg. Voci riclassificazioni tabellari-PDC
/// </summary>
[PrimaryKey("vr_codtric", "vr_codvric", "vr_codpcon", "vr_conto", "vr_codmast", "vr_tipsald")]
[Table("anpvric")]
public partial class anpvric
{
    /// <summary>
    /// Codice tipo riclassificazione
    /// </summary>
    [Key]
    public short vr_codtric { get; set; }

    /// <summary>
    /// Voce riclasificazione (riga)
    /// </summary>
    [Key]
    public int vr_codvric { get; set; }

    /// <summary>
    /// Cod. PDC
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string vr_codpcon { get; set; } = null!;

    /// <summary>
    /// Cod. sottoconto
    /// </summary>
    [Key]
    public int vr_conto { get; set; }

    /// <summary>
    /// Cod. mastro (alternativo al campo sopra)
    /// </summary>
    [Key]
    public int vr_codmast { get; set; }

    /// <summary>
    /// Tipo saldo E=entrambi D=dare A=avere
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string vr_tipsald { get; set; } = null!;

    public short vr_tipoval { get; set; }

    public short vr_tipovalces { get; set; }
}
