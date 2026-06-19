using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Quotazioni giornaliere Cambi (tabella valute)
/// </summary>
[PrimaryKey("wx_codvalu", "wx_dtvalid")]
[Table("cambi")]
public partial class cambi
{
    /// <summary>
    /// Codice valuta
    /// </summary>
    [Key]
    public short wx_codvalu { get; set; }

    /// <summary>
    /// Data della quotazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime wx_dtvalid { get; set; }

    /// <summary>
    /// Quotazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal wx_cambio { get; set; }

    [ForeignKey("wx_codvalu")]
    [InverseProperty("cambis")]
    public virtual tabvalu wx_codvaluNavigation { get; set; } = null!;
}
