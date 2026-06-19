using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ttf_codart", "ttf_codmaga", "codditt")]
[Table("zzforecast")]
public partial class zzforecast
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ttf_codart { get; set; } = null!;

    /// <summary>
    /// Codice magazzino
    /// </summary>
    [Key]
    public short ttf_codmaga { get; set; }

    /// <summary>
    /// Quantità impegnata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttf_impeg3M { get; set; }

    /// <summary>
    /// Data di consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ttf_datcons3M { get; set; }

    /// <summary>
    /// Quantità impegnata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ttf_impeg9M { get; set; }

    /// <summary>
    /// Data di consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ttf_datcons9M { get; set; }
}
