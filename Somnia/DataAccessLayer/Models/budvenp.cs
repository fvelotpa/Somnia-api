using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Budget vendite : dettaglio forme di pagamento
/// </summary>
[PrimaryKey("bvp_tipork", "bvp_anno", "bvp_mese", "bvp_settim", "bvp_tippaga", "bvp_giornipag", "codditt")]
[Table("budvenp")]
public partial class budvenp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo rk (mensile o settimanale)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string bvp_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short bvp_anno { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    [Key]
    public short bvp_mese { get; set; }

    /// <summary>
    /// Settimana dell&apos;anno
    /// </summary>
    [Key]
    public short bvp_settim { get; set; }

    /// <summary>
    /// Tipo pag.
    /// </summary>
    [Key]
    public short bvp_tippaga { get; set; }

    /// <summary>
    /// Giorni pagamento
    /// </summary>
    [Key]
    public short bvp_giornipag { get; set; }

    /// <summary>
    /// Percentuale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bvp_perc { get; set; }
}
