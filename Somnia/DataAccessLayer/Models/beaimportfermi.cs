using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("beaimportfermi")]
[Index("bef_dtorains", "bef_barcode", "codditt", "bef_trattato", Name = "beaimportfermi_Keysec")]
public partial class beaimportfermi
{
    [StringLength(50)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int bef_progr { get; set; }

    /// <summary>
    /// barcode per la join con avlavp (riferimento gestionale)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bef_barcode { get; set; } = null!;

    /// <summary>
    /// Data/ora lettura data da beatreex
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bef_dtorains { get; set; }

    /// <summary>
    /// rilevato su avlavp S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bef_trattato { get; set; } = null!;

    /// <summary>
    /// ordine beatreex
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string bef_beaord { get; set; } = null!;

    /// <summary>
    /// riga ordine beatreex
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bef_beariga { get; set; } = null!;

    /// <summary>
    /// macchina beatreex (centro business)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bef_beamacc { get; set; } = null!;

    /// <summary>
    /// data/ora primo fermo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bef_datini { get; set; }

    /// <summary>
    /// data/ora ultimo fermo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bef_datfin { get; set; }

    /// <summary>
    /// tempo di fermo (in secondi)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bef_durata { get; set; }

    /// <summary>
    /// causale fermo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bef_causale { get; set; }

    /// <summary>
    /// descrizione causale fermo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bef_descausale { get; set; }

    /// <summary>
    /// progressivo di avlavp di collegamento
    /// </summary>
    public int bef_lavpp { get; set; }

    /// <summary>
    /// dataora in cui ho gestito il record su avlavp
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bef_lavpins { get; set; }

    /// <summary>
    /// note per utente compilate in automatico da bus in fase di import o passaggio dati su avlavp
    /// </summary>
    [Unicode(false)]
    public string? bef_notebus { get; set; }

    /// <summary>
    /// causale fermo specifica
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bef_causale2 { get; set; }

    /// <summary>
    /// descrizione causale fermo specifica
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bef_descausale2 { get; set; }
}
