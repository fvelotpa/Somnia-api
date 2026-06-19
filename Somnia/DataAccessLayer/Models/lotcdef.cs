using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi def. per articolo/mag.Lotto/commessa
/// </summary>
[PrimaryKey("ld_codart", "ld_magaz", "ld_commeca", "ld_lotto", "ld_fase", "ld_ubicaz", "codditt")]
[Table("lotcdef")]
public partial class lotcdef
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ld_codart { get; set; } = null!;

    /// <summary>
    /// cod. magazzino
    /// </summary>
    [Key]
    public short ld_magaz { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    [Key]
    public int ld_commeca { get; set; }

    /// <summary>
    /// lotto
    /// </summary>
    [Key]
    public int ld_lotto { get; set; }

    /// <summary>
    /// giacenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ld_quant { get; set; }

    /// <summary>
    /// valore giacenza
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ld_valore { get; set; }

    /// <summary>
    /// tipo valorizz. attribuito alla giac.
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ld_tipval { get; set; } = null!;

    /// <summary>
    /// quantità totale carichi  (tutti su quel magazzino/articolo/ecc. anche i non valorizzanti!)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ld_qtacar { get; set; }

    /// <summary>
    /// Valore carichi  (tutti su quel magazzino/articolo/ecc. anche i non valorizzanti!)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ld_vqtacar { get; set; }

    /// <summary>
    /// id. fase
    /// </summary>
    [Key]
    public short ld_fase { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string ld_ubicaz { get; set; } = null!;

    /// <summary>
    /// Giacenza iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ld_giaini { get; set; }

    /// <summary>
    /// Valore Giacenza iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ld_vgiaini { get; set; }
}
