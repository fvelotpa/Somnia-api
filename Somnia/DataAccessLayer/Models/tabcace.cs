using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Categorie cespiti (=raggruppamenti)
/// </summary>
[Table("tabcace")]
public partial class tabcace
{
    /// <summary>
    /// Cod. cat. cespiti
    /// </summary>
    [Key]
    public short tb_codcace { get; set; }

    /// <summary>
    /// Descr. categoria cespiti
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string tb_descace { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_alminis { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_alantic { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_ammtok { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_ammant { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipben { get; set; } = null!;

    /// <summary>
    /// Amm. fiscale dimezzato nel primo anno (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fisdim { get; set; } = null!;

    /// <summary>
    /// Tipo Ammort. civilistco nel primo anno (S/N/M)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cividim { get; set; } = null!;

    public int tb_cocesp { get; set; }

    public int tb_coamm { get; set; }

    public int tb_coamant { get; set; }

    public int tb_cofoamm { get; set; }

    public int tb_cofoant { get; set; }

    public int tb_codiffamm { get; set; }

    public int tb_codiffon { get; set; }

    /// <summary>
    /// Si tratta di spese di manut. eccedenti il 5% ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_speseman { get; set; } = null!;

    [InverseProperty("ae_codcaceNavigation")]
    public virtual ICollection<anacesp> anacesps { get; set; } = new List<anacesp>();
}
