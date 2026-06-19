using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici  a barre (articoli)
/// </summary>
[PrimaryKey("bc_code", "codditt")]
[Table("barcode")]
[Index("bc_codart", "bc_datins", "bc_code", Name = "barcode_i124_1")]
public partial class barcode
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bc_codart { get; set; } = null!;

    /// <summary>
    /// Data inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bc_datins { get; set; }

    /// <summary>
    /// Codice a barre
    /// </summary>
    [Key]
    [StringLength(255)]
    [Unicode(false)]
    public string bc_code { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura/Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? bc_unmis { get; set; }

    /// <summary>
    /// Quantita&apos; confezione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bc_quant { get; set; }

    /// <summary>
    /// Ora inserimento
    /// </summary>
    public int bc_orins { get; set; }

    /// <summary>
    /// Data ultimo aggiornam.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bc_datagg { get; set; }

    /// <summary>
    /// Ora ultimo aggiornam.
    /// </summary>
    public int bc_oragg { get; set; }

    /// <summary>
    /// Tipo: E=ean13, C=Code39, 2=2su5 interleaved, 8=Ean8,I=ISBN, F=farmaceutico, A=AltroIndustr., U=UPC
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bc_tipo { get; set; } = null!;

    /// <summary>
    /// taglia (TCO)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? bc_tagl { get; set; }

    /// <summary>
    /// id. di fase (rel 13)
    /// </summary>
    public short bc_fase { get; set; }

    /// <summary>
    /// Divisore Barcode GS1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bc_divisore { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bc_ultagg { get; set; }

    [ForeignKey("bc_codart, codditt")]
    [InverseProperty("barcodes")]
    public virtual artico artico { get; set; } = null!;
}
