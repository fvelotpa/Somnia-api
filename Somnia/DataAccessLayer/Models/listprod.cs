using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Lista di produzione (righe)
/// </summary>
[PrimaryKey("lp_progr", "codditt")]
[Table("listprod")]
public partial class listprod
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_progr { get; set; }

    /// <summary>
    /// Cod. articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lp_codart { get; set; } = null!;

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lp_unmis { get; set; } = null!;

    /// <summary>
    /// N. colli
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_colli { get; set; }

    /// <summary>
    /// Unità misura pricipale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lp_ump { get; set; } = null!;

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_quant { get; set; }

    /// <summary>
    /// Data consegna prevista
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lp_datcons { get; set; }

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    public short lp_codmaga { get; set; }

    /// <summary>
    /// Cod. commessa c.a.
    /// </summary>
    public int lp_commeca { get; set; }

    /// <summary>
    /// sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string lp_subcommeca { get; set; } = null!;

    public int lp_codclie { get; set; }

    public int lp_lotto { get; set; }

    /// <summary>
    /// Data ordine (per validità d.b.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lp_datord { get; set; }

    /// <summary>
    /// cod. lista produzione
    /// </summary>
    public short lp_codlpro { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    public short lp_fase { get; set; }

    /// <summary>
    /// Chiave di collegamento con schedulatore NETPRO
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? lp_netpid { get; set; }

    /// <summary>
    /// Status dell&apos;ordine sullo schedulatore NETPRO
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? lp_netpstatus { get; set; }

    /// <summary>
    /// Codice della Distinta Base
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? lp_disbas { get; set; }

    /// <summary>
    /// Versione della distinta base
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string lp_disbasvers { get; set; } = null!;

    /// <summary>
    /// q.tà residua (mrp)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_qtaresmrp { get; set; }
}
