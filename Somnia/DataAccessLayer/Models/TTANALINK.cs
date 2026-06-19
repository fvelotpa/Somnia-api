using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "anl_anconto", "anl_acconto", "codditt")]
[Table("TTANALINK")]
public partial class TTANALINK
{
    [Key]
    public int instid { get; set; }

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

    [StringLength(50)]
    [Unicode(false)]
    public string? anl_andescr1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? anl_acdescr1 { get; set; }
}
