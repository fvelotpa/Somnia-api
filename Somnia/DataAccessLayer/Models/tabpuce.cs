using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Punto cespiti (ministeriale)
/// </summary>
[Table("tabpuce")]
public partial class tabpuce
{
    /// <summary>
    /// cod punto cespiti
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string tb_codpuce { get; set; } = null!;

    /// <summary>
    /// descr punto cespiti
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tb_despuce { get; set; }

    /// <summary>
    /// specie cespiti
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string tb_spce { get; set; } = null!;

    /// <summary>
    /// ident. punto (anche zero)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tb_idpuce { get; set; } = null!;

    /// <summary>
    /// categoria cespite (proposta)
    /// </summary>
    public short tb_cace { get; set; }

    /// <summary>
    /// cod. tabella contabilizz. cespiti
    /// </summary>
    public short tb_coce { get; set; }

    /// <summary>
    /// tipo bene Mobile/Immateriale/B=immobile /A=avviamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipbene { get; set; } = null!;

    /// <summary>
    /// Anni ammortamento anticipato
    /// </summary>
    public short tb_anamant { get; set; }

    /// <summary>
    /// Aliquota ammortamento ministeriale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_alminis { get; set; }

    /// <summary>
    /// Aliquota amm. anticipato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_alantic { get; set; }

    /// <summary>
    /// Aliquota amm. accellerato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_alamacc { get; set; }

    /// <summary>
    /// Aliquota amm. simulato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_alsim { get; set; }

    /// <summary>
    /// Aliquota  indeducibilità uso promiscuo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percdedup { get; set; }

    /// <summary>
    /// Possibile ammortamento (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ammtok { get; set; } = null!;

    [ForeignKey("tb_spce")]
    [InverseProperty("tabpuces")]
    public virtual tabspce tb_spceNavigation { get; set; } = null!;
}
