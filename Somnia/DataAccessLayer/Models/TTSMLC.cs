using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codart", "tt_fase", "codditt")]
[Table("TTSMLC")]
public partial class TTSMLC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    /// <summary>
    /// Costi per i materiali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_cmat { get; set; }

    /// <summary>
    /// Costi per le lavorazioni interne
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_clavint { get; set; }

    /// <summary>
    /// Costi per le lavorazioni esterne
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_clavest { get; set; }

    /// <summary>
    /// Costi indiretti industriali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_cindind { get; set; }

    /// <summary>
    /// Costi fissi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_cfissi { get; set; }

    /// <summary>
    /// Prezzo di vendita
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_prezven { get; set; }

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    [Key]
    public short tt_fase { get; set; }
}
