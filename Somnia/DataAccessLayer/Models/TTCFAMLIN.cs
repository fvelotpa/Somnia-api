using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tl_codcfam", "tl_codling", "codditt")]
[Table("TTCFAMLIN")]
public partial class TTCFAMLIN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tl_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. lingua
    /// </summary>
    [Key]
    public short tl_codling { get; set; }

    /// <summary>
    /// Descr. Linea in lingua
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tl_descfam { get; set; }

    /// <summary>
    /// desc. lingua (elimina unbound)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tl_desling { get; set; }
}
