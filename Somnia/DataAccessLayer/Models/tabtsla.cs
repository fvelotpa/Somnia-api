using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi SLA (CS)
/// </summary>
[PrimaryKey("tb_codtsla", "codditt")]
[Table("tabtsla")]
public partial class tabtsla
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice SLA
    /// </summary>
    [Key]
    public short tb_codtsla { get; set; }

    /// <summary>
    /// Descrizione SLA
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_destsla { get; set; }

    /// <summary>
    /// Calcolo : Giorni o Ore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ggore { get; set; } = null!;

    /// <summary>
    /// n. giorni o ore per bassa priorità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_ngioorebas { get; set; }

    /// <summary>
    /// n. giorni o ore per media priorità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_ngiooremed { get; set; }

    /// <summary>
    /// n. giorni o ore per alta priorità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_ngioorealt { get; set; }

    /// <summary>
    /// Conteggia nel calcolo i giorni festivi S=anche sabati e domeniche N=nè sabato nè domenica T=si sabato, no domeniche
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_contfest { get; set; } = null!;

    /// <summary>
    /// dalle (mattino)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dal1 { get; set; }

    /// <summary>
    /// alle (mattino)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_al1 { get; set; }

    /// <summary>
    /// dalle (pomeriggio)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_dal2 { get; set; }

    /// <summary>
    /// alle (pomeriggio)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_al2 { get; set; }
}
