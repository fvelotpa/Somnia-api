using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Pallets testate (unità logistiche)
/// </summary>
[PrimaryKey("tp_idpall", "codditt")]
[Table("tpallet")]
[Index("codditt", Name = "tpallet_KEYTER")]
public partial class tpallet
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// ID Pallet (numerico di 12 code 39 barcode) progressivo
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string tp_idpall { get; set; } = null!;

    /// <summary>
    /// Tipo pallett S=monolotto M=multilotto / mutiprodotto (multilotto solo per spediz)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_tipo { get; set; } = null!;

    /// <summary>
    /// Generico (=prestampato, all&apos;origine) S=si N=No
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_generico { get; set; } = null!;

    /// <summary>
    /// Ricevimento o spedizione R=ricevimento S=spedizione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_ricsped { get; set; } = null!;

    /// <summary>
    /// sscc
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tp_sscc { get; set; }

    /// <summary>
    /// Data e ora di generazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tp_datins { get; set; }

    /// <summary>
    /// descrizione pallet
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tp_despall { get; set; }

    /// <summary>
    /// cod. vuoto (non obbl.)
    /// </summary>
    public short tp_codcvuo { get; set; }

    /// <summary>
    /// pacco in spedizione bloccato (=chiuso) N=no S=si
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_blocc { get; set; } = null!;
}
