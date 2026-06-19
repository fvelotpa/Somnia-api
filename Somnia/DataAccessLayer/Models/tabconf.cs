using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Configuratori di prodotto
/// </summary>
[PrimaryKey("tb_codconf", "codditt")]
[Table("tabconf")]
public partial class tabconf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. config.
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codconf { get; set; } = null!;

    /// <summary>
    /// Descr. configuratore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desconf { get; set; }

    [InverseProperty("tabconf")]
    public virtual ICollection<chidef> chidefs { get; set; } = new List<chidef>();

    [InverseProperty("tabconf")]
    public virtual ICollection<insiemi> insiemis { get; set; } = new List<insiemi>();

    [InverseProperty("tabconf")]
    public virtual ICollection<regole> regoles { get; set; } = new List<regole>();
}
