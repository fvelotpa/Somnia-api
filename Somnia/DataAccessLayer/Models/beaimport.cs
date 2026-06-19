using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("beaimport")]
[Index("be_dtorains", "be_barcode", "be_trattato", "codditt", Name = "beaimport_Keysec")]
public partial class beaimport
{
    [StringLength(50)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int be_progr { get; set; }

    /// <summary>
    /// barcode per la join con avlavp (riferimento gestionale)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string be_barcode { get; set; } = null!;

    /// <summary>
    /// Data/ora lettura data da beatreex
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime be_dtorains { get; set; }

    /// <summary>
    /// Quantità buona (al netto degli scarti e della qta fatta in attrezzaggio)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal be_qta { get; set; }

    /// <summary>
    /// Quantità buona (al netto degli scarti) fatta in attrezzaggio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal be_qtaatt { get; set; }

    /// <summary>
    /// Quantità scartata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal be_qtascart { get; set; }

    /// <summary>
    /// data/ora inizio lavorazione del barcode
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime be_datini { get; set; }

    /// <summary>
    /// data/ora fine lavorazione (se lavorazione non finita, la data/ora in cui abbiamo letto i dati da beatreex)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime be_datfin { get; set; }

    /// <summary>
    /// stato gestionale beatreex  (A=Aperto, C=Chiuso, L=InLavoro, S=Sospeso, T=Trasmesso)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string be_beastato { get; set; } = null!;

    /// <summary>
    /// rilevato su avlavp S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string be_trattato { get; set; } = null!;

    /// <summary>
    /// ordine beatreex
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string be_beaord { get; set; } = null!;

    /// <summary>
    /// riga ordine beatreex
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string be_beariga { get; set; } = null!;

    /// <summary>
    /// operazione beatreex
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string be_beaop { get; set; } = null!;

    /// <summary>
    /// macchina beatreex (centro business)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string be_beamacc { get; set; } = null!;

    /// <summary>
    /// collegametno con AVLAVP.lce_progr (viene compilato solo su rk con qta prodotte)
    /// </summary>
    public int be_lavpp { get; set; }

    /// <summary>
    /// dataora in cui ho gestito il record su avlavp
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? be_lavpins { get; set; }

    /// <summary>
    /// note per utente compilate in automatico da bus in fase di import o passaggio dati su avlavp
    /// </summary>
    [Unicode(false)]
    public string? be_notebus { get; set; }

    /// <summary>
    /// tempo totale effettivo lavorato (tempo lavoro + attrezzaggio + fermi)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal be_tempotot { get; set; }

    /// <summary>
    /// tempo attrezzaggio totale (è un dicui di be_tempotot)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal be_attrtot { get; set; }

    /// <summary>
    /// tempo fermi totale (è un dicui di be_tempotot)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal be_fermitot { get; set; }
}
