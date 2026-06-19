using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Descrizioni in lingua  (articoli)
/// </summary>
[PrimaryKey("ax_codart", "ax_codvalu", "codditt")]
[Table("artval")]
public partial class artval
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
    public string ax_codart { get; set; } = null!;

    /// <summary>
    /// Codice lingua
    /// </summary>
    [Key]
    public short ax_codvalu { get; set; }

    /// <summary>
    /// Descrizione articolo (in lingua)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ax_descr { get; set; }

    /// <summary>
    /// Descrizione articolo (2.a parte)(in lingua)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ax_desint { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ax_ultagg { get; set; }

    /// <summary>
    /// Note in lingua
    /// </summary>
    [Unicode(false)]
    public string? ax_note { get; set; }

    /// <summary>
    /// Titolo Web
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ax_webdescr { get; set; }

    /// <summary>
    /// Descrizione Web
    /// </summary>
    [Unicode(false)]
    public string? ax_webnote { get; set; }

    [ForeignKey("ax_codart, codditt")]
    [InverseProperty("artvals")]
    public virtual artico artico { get; set; } = null!;

    [ForeignKey("ax_codvalu")]
    [InverseProperty("artvals")]
    public virtual tabling ax_codvaluNavigation { get; set; } = null!;
}
