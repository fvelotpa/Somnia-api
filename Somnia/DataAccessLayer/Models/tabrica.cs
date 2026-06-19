using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Indicatori dei compensi
/// </summary>
[PrimaryKey("tb_codrica", "tb_tipatt", "tb_codgru")]
[Table("tabrica")]
public partial class tabrica
{
    /// <summary>
    /// Codice attività Istat
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codrica { get; set; } = null!;

    /// <summary>
    /// Tipo attività: A=impresa B=professionale
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipatt { get; set; } = null!;

    /// <summary>
    /// Codice gruppo omogeneo
    /// </summary>
    [Key]
    public short tb_codgru { get; set; }

    /// <summary>
    /// Redd.impr.: voce del costo del venduto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_acosven { get; set; }

    /// <summary>
    /// Redd.impr.: voce dei compensi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_acompes { get; set; }

    /// <summary>
    /// Redd.impr.: voce degli acquisti di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aacqser { get; set; }

    /// <summary>
    /// Redd.impr.: voce dei beni strumentali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_abenstr { get; set; }

    /// <summary>
    /// Redd.impr.: voce del costo del vend./prod.servizi al quadrato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aserqua { get; set; }

    /// <summary>
    /// Redd.prof.: voce dei compensi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_bcosven { get; set; }

    /// <summary>
    /// Redd.prof.: voce dei consumi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_bconsum { get; set; }

    /// <summary>
    /// Redd.prof.: voce dei beni strumentali
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_bbenstr { get; set; }

    /// <summary>
    /// Redd.prof.: voce delle altre spese
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_baltspe { get; set; }
}
