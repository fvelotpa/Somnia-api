using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "cop_commeca", "cop_opnome", "cop_codruaz", "codditt")]
[Table("TTCOMOP")]
public partial class TTCOMOP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Id. della commessa
    /// </summary>
    [Key]
    public int cop_commeca { get; set; }

    /// <summary>
    /// nome operatore
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string cop_opnome { get; set; } = null!;

    /// <summary>
    /// Ruolo aziendale
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cop_codruaz { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? cop_desruaz { get; set; }
}
