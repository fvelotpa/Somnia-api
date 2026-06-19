using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi corr. per articolo/mag.Lotto/commessa
/// </summary>
[PrimaryKey("lp_codart", "lp_magaz", "lp_commeca", "lp_lotto", "lp_fase", "lp_ubicaz", "codditt")]
[Table("lotcpro")]
public partial class lotcpro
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
    public string lp_codart { get; set; } = null!;

    /// <summary>
    /// cod. magazzino
    /// </summary>
    [Key]
    public short lp_magaz { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    [Key]
    public int lp_commeca { get; set; }

    /// <summary>
    /// lotto
    /// </summary>
    [Key]
    public int lp_lotto { get; set; }

    /// <summary>
    /// id. fase
    /// </summary>
    [Key]
    public short lp_fase { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string lp_ubicaz { get; set; } = null!;

    /// <summary>
    /// giacenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_esist { get; set; }

    /// <summary>
    /// quantità totale carichi (tutti su quel magazzino/articolo/ecc. anche i non valorizzanti!)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_qtalif { get; set; }

    /// <summary>
    /// Valore carichi  (tutti su quel magazzino/articolo/ecc. anche i non valorizzanti!)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lp_vqtalif { get; set; }

    /// <summary>
    /// Giacenza iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_giaini { get; set; }

    /// <summary>
    /// Valore Giacenza iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lp_vgiaini { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_prenot { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_ordin { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_impeg { get; set; }

    /// <summary>
    /// Valore Prenotato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lp_vprenot { get; set; }

    /// <summary>
    /// Valore Ordinato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lp_vordin { get; set; }

    /// <summary>
    /// Valore Impegnato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lp_vimpeg { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lp_ultagg { get; set; }
}
