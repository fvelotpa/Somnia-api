using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati aggiuntivi parcellazione
/// </summary>
[Table("anaditpa")]
[Index("codditt", Name = "anaditpa_codditt", IsUnique = true)]
public partial class anaditpa
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// applica cassa commercialisti S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string acs_appcomm { get; set; } = null!;

    /// <summary>
    /// cod. voce parcellazione cassa comemrcialisti
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string acs_codvpar { get; set; } = null!;

    /// <summary>
    /// cod. tipo bf predefinito
    /// </summary>
    public short acs_codtpbf { get; set; }

    /// <summary>
    /// cod. cliente privato
    /// </summary>
    public int acs_clipriv { get; set; }

    /// <summary>
    /// applica enasarco S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string acs_appenas { get; set; } = null!;

    /// <summary>
    /// Perc. cassa comemrcialisti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal acs_cascom { get; set; }

    /// <summary>
    /// cod. voce parcellazione &apos;come da contratto&apos;
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string acs_codvparco { get; set; } = null!;

    /// <summary>
    /// cod. voce parcellazione spese generali
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string acs_codvparsg { get; set; } = null!;

    /// <summary>
    /// cod. voce parcellazione storno acconti
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string acs_codvparsa { get; set; } = null!;

    /// <summary>
    /// applica spese generalii S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string acs_appspegen { get; set; } = null!;

    /// <summary>
    /// Perc. spese generali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal acs_spegen { get; set; }

    /// <summary>
    /// cod. agg. rit. acc. per privati (senza partita iva)
    /// </summary>
    public short acs_codrtacp { get; set; }
}
