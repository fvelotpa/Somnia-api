using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("TTLISTINI")]
[Index("lc_codart", "lc_codlavo", "lc_conto", "lc_listino", "lc_codvalu", "lc_codtpro", "lc_datagg", "lc_daquant", "lc_fase", "instid", Name = "TTLISTINI_lc_key1")]
[Index("lc_progrtmp", Name = "TTLISTINI_lc_progrtmp", IsUnique = true)]
public partial class TTLISTINI
{
    public int instid { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id provvisiorio record (da non ereditare su LISTINI!!!)
    /// </summary>
    [Key]
    public int lc_progrtmp { get; set; }

    /// <summary>
    /// id del record nel residente
    /// </summary>
    public int lc_progr { get; set; }

    /// <summary>
    /// Codice Var 1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lc_codart { get; set; } = null!;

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
    /// Tipo (C/F)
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
    /// un. misura prezzo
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
    /// Prezzo netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lc_netto { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? lc_desart { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? lc_descr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? lc_deslavo { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? lc_desvalu { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? lc_destpro { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? lc_deslist { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public int lc_fase { get; set; }

    /// <summary>
    /// descrizione della fase per l&apos;articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? lc_desfase { get; set; }

    /// <summary>
    /// timestamp per controllo concorrenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lc_ultagg { get; set; }

    /// <summary>
    /// Codice casella (solo per articoli neutri CP2)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string lc_codcas { get; set; } = null!;
}
