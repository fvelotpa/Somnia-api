using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Comuni e CAP
/// </summary>
[Table("comuni")]
public partial class comuni
{
    /// <summary>
    /// Cod. Comune (chiave di 5 car.)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string co_codcomu { get; set; } = null!;

    /// <summary>
    /// Denominazione comune
    /// </summary>
    [StringLength(65)]
    [Unicode(false)]
    public string co_denom { get; set; } = null!;

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string co_prov { get; set; } = null!;

    /// <summary>
    /// Cod. catastale nuovo comunue (fusione) quando soppresso
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? co_codcat { get; set; }

    /// <summary>
    /// Cod. avviam. postale (CAP)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? co_cap { get; set; }

    /// <summary>
    /// Prefisso telefonico
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? co_preftel { get; set; }

    /// <summary>
    /// Cod. Istat
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? co_codistat { get; set; }

    /// <summary>
    /// Denominazione comune in lingua minoranze linguistiche
    /// </summary>
    [StringLength(65)]
    [Unicode(false)]
    public string? co_denomlin { get; set; }

    /// <summary>
    /// Soppresso (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string co_soppresso { get; set; } = null!;

    /// <summary>
    /// data istituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_datini { get; set; }

    /// <summary>
    /// data soppressione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? co_datfin { get; set; }

    /// <summary>
    /// Cod. catastale (per Cod. Fisc.)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string co_codcom4 { get; set; } = null!;
}
