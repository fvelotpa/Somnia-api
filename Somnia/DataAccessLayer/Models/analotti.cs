using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Lotti
/// </summary>
[PrimaryKey("alo_codart", "alo_lotto", "codditt")]
[Table("analotti")]
[Index("alo_dtcarbus", Name = "analotti_alo_dtcarbus")]
[Index("alo_dtscad", Name = "analotti_alo_dtscad")]
[Index("alo_lottox", "alo_codart", Name = "analotti_lottox")]
public partial class analotti
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string alo_codart { get; set; } = null!;

    /// <summary>
    /// Codice lotto
    /// </summary>
    [Key]
    public int alo_lotto { get; set; }

    /// <summary>
    /// Descrizione lotto
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? alo_descr { get; set; }

    /// <summary>
    /// ID Lotto testo
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string alo_codalf { get; set; } = null!;

    /// <summary>
    /// Data prep./produzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? alo_dtprep { get; set; }

    /// <summary>
    /// Data scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime alo_dtscad { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? alo_note { get; set; }

    /// <summary>
    /// cod. param. qualità lotto (=sottogruppo merc) . fino qui NET 2011
    /// </summary>
    public short alo_codpqua { get; set; }

    /// <summary>
    /// Lotto alfanumerico
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string alo_lottox { get; set; } = null!;

    /// <summary>
    /// Cod. modalità di creazione lotto alfanum (tablotx) impostato in automatico da routine per creare lotto. se = 0 cod lotto creato manualmente
    /// </summary>
    public short alo_codlotx { get; set; }

    /// <summary>
    /// Nazione di origine / di produzione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? alo_nazorig { get; set; }

    /// <summary>
    /// Nazione di provenienza
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? alo_nazprov { get; set; }

    /// <summary>
    /// Data ultima modifica (gestione manuale)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? alo_ultagg { get; set; }

    /// <summary>
    /// Datalibera, gestione manuale
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? alo_dtlibera { get; set; }

    /// <summary>
    /// Descrizione lotto 2
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? alo_descr2 { get; set; }

    /// <summary>
    /// Note 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? alo_note2 { get; set; }

    /// <summary>
    /// Data primo carico in Business (normalmente data ddt ricevuto)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime alo_dtcarbus { get; set; }

    /// <summary>
    /// Paese di origine per cessioni (dal 2022)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? alo_paeorigv { get; set; }
}
