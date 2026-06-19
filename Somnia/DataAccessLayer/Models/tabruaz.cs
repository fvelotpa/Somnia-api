using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ruoli aziendali
/// </summary>
[Table("tabruaz")]
public partial class tabruaz
{
    /// <summary>
    /// cod ruolo aziendale
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codruaz { get; set; } = null!;

    /// <summary>
    /// descr ruolo aziendale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desruaz { get; set; }

    /// <summary>
    /// Visibile dal modulo collegamento ad ecommerce S/N 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_webvis { get; set; } = null!;

    [InverseProperty("og_codruazNavigation")]
    public virtual ICollection<organig> organigs { get; set; } = new List<organig>();
}
