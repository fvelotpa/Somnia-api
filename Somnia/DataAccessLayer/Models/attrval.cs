using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Attibuti di valutazione
/// </summary>
[PrimaryKey("atv_codcatq", "atv_codattr", "codditt")]
[Table("attrval")]
public partial class attrval
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod categoria di valutazione
    /// </summary>
    [Key]
    public short atv_codcatq { get; set; }

    /// <summary>
    /// Cod. attributo di valutazione
    /// </summary>
    [Key]
    public short atv_codattr { get; set; }

    /// <summary>
    /// Descr. dell&apos;attributo
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? atv_desattr { get; set; }

    /// <summary>
    /// Peso dell&apos;attributo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal atv_pesoattr { get; set; }

    /// <summary>
    /// Prov. valore :M=manuale; C=da gestionale; L=calcolato localmente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string atv_proven { get; set; } = null!;

    [ForeignKey("atv_codcatq, codditt")]
    [InverseProperty("attrvals")]
    public virtual tabcatq tabcatq { get; set; } = null!;

    [InverseProperty("attrval")]
    public virtual ICollection<valoval> valovals { get; set; } = new List<valoval>();
}
