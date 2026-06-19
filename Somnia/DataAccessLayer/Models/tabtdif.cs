using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi difetti/causali di difettosità
/// </summary>
[PrimaryKey("tb_codtdif", "codditt")]
[Table("tabtdif")]
public partial class tabtdif
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. tipo difetto
    /// </summary>
    [Key]
    public short tb_codtdif { get; set; }

    /// <summary>
    /// Descr. tipo difettosità
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_destdif { get; set; } = null!;

    /// <summary>
    /// Desc. difetto per RNC
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_desrnc { get; set; }

    /// <summary>
    /// Causa difetto per rapporto non conf.
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_causarnc { get; set; }

    /// <summary>
    /// classe della NC (1 o 2 o 3 a seconda della gravità)
    /// </summary>
    public short tb_classernc { get; set; }

    /// <summary>
    /// Disposizioni
    /// </summary>
    [Unicode(false)]
    public string? tb_disposiz { get; set; }

    /// <summary>
    /// da scartare/eliminare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_scartare { get; set; } = null!;

    /// <summary>
    /// Accettare in Deroga
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_deroga { get; set; } = null!;

    /// <summary>
    /// Da rilavorare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_rilavor { get; set; } = null!;

    /// <summary>
    /// Da rendere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_rendere { get; set; } = null!;

    /// <summary>
    /// Effettuare una scelta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cernita { get; set; } = null!;

    /// <summary>
    /// RNC per sottolotto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_rncsotl { get; set; } = null!;
}
