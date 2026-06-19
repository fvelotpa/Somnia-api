using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamenti tra PC di CG e PC di CA
/// </summary>
[PrimaryKey("anl_anconto", "anl_acconto", "codditt")]
[Table("analink")]
public partial class analink
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// conto di CG (anagra)
    /// </summary>
    [Key]
    public int anl_anconto { get; set; }

    /// <summary>
    /// conto di CA (anagca)
    /// </summary>
    [Key]
    public int anl_acconto { get; set; }
}
