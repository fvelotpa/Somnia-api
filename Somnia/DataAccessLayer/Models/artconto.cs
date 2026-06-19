using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "arf_conto", "arf_codart")]
[Table("artconto")]
public partial class artconto
{
    /// <summary>
    /// Cod. Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Conto cli/forn
    /// </summary>
    [Key]
    public int arf_conto { get; set; }

    /// <summary>
    /// Cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string arf_codart { get; set; } = null!;

    /// <summary>
    /// Ready to Release fence
    /// </summary>
    public short arf_rrfence { get; set; }

    /// <summary>
    /// Fattore correzione LeadTime/RRfence
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal arf_fcorrlt { get; set; }

    /// <summary>
    /// % di ripartizione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal arf_percrip { get; set; }

    /// <summary>
    /// Escludi dagli anticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string arf_noant { get; set; } = null!;

    /// <summary>
    /// Escludi dai posticipi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string arf_nopos { get; set; } = null!;

    /// <summary>
    /// Escludi dagli annullamenti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string arf_noann { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? arf_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? arf_opnome { get; set; }
}
