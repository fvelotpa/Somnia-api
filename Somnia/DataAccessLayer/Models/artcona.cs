using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco componenti materiali conai
/// </summary>
[PrimaryKey("ak_codart", "ak_riga", "codditt")]
[Table("artcona")]
public partial class artcona
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. articolo padre kit
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ak_codart { get; set; } = null!;

    /// <summary>
    /// progressivo riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ak_riga { get; set; }

    /// <summary>
    /// cod. componente materiale conai
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ak_codfigli { get; set; } = null!;

    /// <summary>
    /// unità misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ak_ump { get; set; } = null!;

    /// <summary>
    /// quantità di impiego in ump
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ak_quant { get; set; }

    /// <summary>
    /// descr. figlio
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ak_desfigli { get; set; }

    /// <summary>
    /// Composizione:&apos; &apos;=primari, S=secondari, T=terziari&quot;, che può assumere i valori blank=primario, S=secondario, T=terziario;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ak_composiz { get; set; } = null!;

    /// <summary>
    /// Fase articolo
    /// </summary>
    public int ak_fase { get; set; }
}
