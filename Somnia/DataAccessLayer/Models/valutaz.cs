using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valutazione dei fornitori
/// </summary>
[PrimaryKey("va_conto", "va_datval", "codditt")]
[Table("valutaz")]
public partial class valutaz
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. fornitore
    /// </summary>
    [Key]
    public int va_conto { get; set; }

    /// <summary>
    /// data valutazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime va_datval { get; set; }

    /// <summary>
    /// valutazione valida dal
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime va_dal { get; set; }

    /// <summary>
    /// valutazione valida fino al
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime va_al { get; set; }

    /// <summary>
    /// cod. di valutaz. sintetica del fornitore (A/B/C ecc)
    /// </summary>
    public short va_codvalf { get; set; }

    /// <summary>
    /// punteggio globale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal va_totpunt { get; set; }

    /// <summary>
    /// nome utente compilatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? va_compilat { get; set; }

    /// <summary>
    /// numero consegne effettuate nel periodo
    /// </summary>
    public short va_ncons { get; set; }

    /// <summary>
    /// Tipo certif. (0=no, 1=9001, 2=9002 3=9003, A=Altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string va_tipocert { get; set; } = null!;

    /// <summary>
    /// ente certificatore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? va_entecert { get; set; }

    /// <summary>
    /// scadenza certificazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? va_scadcert { get; set; }

    /// <summary>
    /// data ultima visita ispettiva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? va_dtulvis { get; set; }

    /// <summary>
    /// Esito ultima visita ispettiva
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? va_esulvis { get; set; }

    /// <summary>
    /// Nomi dei valutatori
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? va_nomval { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? va_note { get; set; }
}
