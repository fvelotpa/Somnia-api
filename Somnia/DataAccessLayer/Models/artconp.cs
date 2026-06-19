using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testata configuratore (CP3)
/// </summary>
[PrimaryKey("ac_codconf", "codditt")]
[Table("artconp")]
public partial class artconp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo (indefinito)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ac_codconf { get; set; } = null!;

    /// <summary>
    /// root per gen. cod. articoli
    /// </summary>
    [StringLength(13)]
    [Unicode(false)]
    public string ac_root { get; set; } = null!;

    /// <summary>
    /// Inizializzato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_initial { get; set; } = null!;

    [InverseProperty("artconp")]
    public virtual ICollection<insiemp> insiemps { get; set; } = new List<insiemp>();
}
