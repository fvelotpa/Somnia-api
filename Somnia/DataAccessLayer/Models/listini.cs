using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Listini articoli generici e per clienti/fornitori/valute/promozioni
/// </summary>
[Table("listini")]
[Index("lc_codart", "lc_codlavo", "lc_conto", "lc_listino", "lc_codvalu", "lc_codtpro", "lc_datagg", "lc_daquant", "lc_fase", "codditt", Name = "listini_lc_key0")]
[Index("lc_conto", Name = "listini_lc_keysec")]
[Index("lc_codart", Name = "listini_lc_keyter")]
public partial class listini
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int lc_progr { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lc_codart { get; set; } = null!;

    /// <summary>
    /// Cod. lavoraz.
    /// </summary>
    public short lc_codlavo { get; set; }

    /// <summary>
    /// Codice cliente/fornitore
    /// </summary>
    public int lc_conto { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short lc_codvalu { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public short lc_codtpro { get; set; }

    /// <summary>
    /// Listino
    /// </summary>
    public short lc_listino { get; set; }

    /// <summary>
    /// Data aggiornamento (o inizio validità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lc_datagg { get; set; }

    /// <summary>
    /// Tipo (blank=generico art. C=spec.cl./F=spec.forn./ K=casella gen J=casella per cliente T=task, U=task per cliente, V=voce list.gen Z=voce list cliente)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lc_tipo { get; set; } = null!;

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal lc_prezzo { get; set; }

    /// <summary>
    /// Data scadenza/fine validita&apos; del prezzo/listino
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lc_datscad { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lc_daquant { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lc_aquant { get; set; }

    /// <summary>
    /// Per qta rif. listino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lc_perqta { get; set; }

    /// <summary>
    /// un. misura prezzo (non usato)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lc_unmis { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? lc_note { get; set; }

    /// <summary>
    /// Prezzo netto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lc_netto { get; set; } = null!;

    /// <summary>
    /// fase
    /// </summary>
    public short lc_fase { get; set; }

    /// <summary>
    /// timestamp per concorrenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lc_ultagg { get; set; }

    /// <summary>
    /// Codice casella (solo per articoli neutri CP2)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string lc_codcas { get; set; } = null!;

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    public int lc_coddest { get; set; }
}
