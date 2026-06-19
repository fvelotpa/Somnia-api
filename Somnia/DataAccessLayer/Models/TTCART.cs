using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mx_riga", "codditt")]
[Table("TTCART")]
[Index("mx_codart", Name = "TTCART_keysei")]
public partial class TTCART
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int mx_riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string mx_codart { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? mx_descr { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? mx_desint { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mx_note { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string mx_unmis { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_colli { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mx_ump { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_quant { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal mx_prezzo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_scont2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_scont3 { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_scont6 { get; set; }

    /// <summary>
    /// Misura 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_misura1 { get; set; }

    /// <summary>
    /// Misura 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_misura2 { get; set; }

    /// <summary>
    /// Misura 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_misura3 { get; set; }

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mx_perqta { get; set; }

    /// <summary>
    /// Flag prz netto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mx_flprznet { get; set; } = null!;

    /// <summary>
    /// data consegna
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mx_datcons { get; set; }
}
