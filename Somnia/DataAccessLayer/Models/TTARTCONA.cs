using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ak_codart", "ak_riga", "codditt")]
[Table("TTARTCONA")]
public partial class TTARTCONA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. articolo padre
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
}
