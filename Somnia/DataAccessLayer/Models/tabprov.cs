using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sigle provincie
/// </summary>
[Table("tabprov")]
public partial class tabprov
{
    /// <summary>
    /// Codice provincia
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_codprov { get; set; } = null!;

    /// <summary>
    /// Descrizione provincia
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desprov { get; set; }

    /// <summary>
    /// Codice regione
    /// </summary>
    public short tb_codregi { get; set; }

    /// <summary>
    /// Descrizione autorizzazione bollo virtuale (per Fedra)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? tb_bolvir { get; set; }

    [InverseProperty("ac_codprovNavigation")]
    public virtual ICollection<aliccium> aliccia { get; set; } = new List<aliccium>();
}
