using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Inform su articolo/fase per art. gestiti a fasi
/// </summary>
[PrimaryKey("af_codart", "af_fase", "codditt")]
[Table("artfasi")]
public partial class artfasi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string af_codart { get; set; } = null!;

    /// <summary>
    /// id. di fase
    /// </summary>
    [Key]
    public short af_fase { get; set; }

    /// <summary>
    /// descrizione della fase per l&apos;articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? af_descr { get; set; }

    /// <summary>
    /// tipo lavorazione
    /// </summary>
    public short af_codlavo { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? af_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? af_opnome { get; set; }

    /// <summary>
    /// LLC fase
    /// </summary>
    public short af_livmindb { get; set; }

    /// <summary>
    /// Ready to Release fence (utilizzato=lead time...)
    /// </summary>
    public short af_rrfence { get; set; }

    /// <summary>
    /// Fattore correzione LeadTime/RRfence
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal af_fcorrlt { get; set; }

    /// <summary>
    /// Make or Buy ( B=buy, blank=come da distinta)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string af_makebuy { get; set; } = null!;

    /// <summary>
    /// Cod. dimensione ca
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string af_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string af_coddicv { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro di costo/ecc (per l&apos;applic. degli schemi)
    /// </summary>
    public short af_codtcdc { get; set; }

    /// <summary>
    /// magazzino di stock
    /// </summary>
    public short af_magstock { get; set; }
}
