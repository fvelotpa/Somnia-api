using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("beaimportlotti")]
public partial class beaimportlotti
{
    [StringLength(50)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int bel_progr { get; set; }

    /// <summary>
    /// barcode per la join con avlavp (riferimento gestionale)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bel_barcode { get; set; } = null!;

    /// <summary>
    /// Data/ora lettura data da beatreex
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bel_dtorains { get; set; }

    /// <summary>
    /// dataora in cui è stato prodotto/consumato
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bel_dtoraprod { get; set; }

    /// <summary>
    /// rilevato su avlavp S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bel_trattato { get; set; } = null!;

    /// <summary>
    /// T = articolo prodotto, U = articolo consumato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bel_tipork { get; set; } = null!;

    /// <summary>
    /// cod. articolo (se gestito a fasi + &apos;.&apos; + fase)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string bel_codart { get; set; } = null!;

    /// <summary>
    /// qta prodotta (solo per tipork T)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bel_qta { get; set; }

    /// <summary>
    /// ordine beatreex
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string bel_beaord { get; set; } = null!;

    /// <summary>
    /// riga ordine beatreex
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bel_beariga { get; set; } = null!;

    /// <summary>
    /// operazione beatreex
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bel_beaop { get; set; } = null!;

    /// <summary>
    /// macchina beatreex (centro business)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bel_beamacc { get; set; } = null!;

    /// <summary>
    /// note per utente compilate in automatico da bus in fase di import o passaggio dati su avlavp
    /// </summary>
    [Unicode(false)]
    public string? bel_notebus { get; set; }

    /// <summary>
    /// progressivo di avlavp di collegamento
    /// </summary>
    public int bel_lavpp { get; set; }

    /// <summary>
    /// lotto prodotto / consumato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bel_lotto { get; set; } = null!;
}
