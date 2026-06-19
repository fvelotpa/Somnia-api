using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tt_conto", "codditt", "instid", "tt_coddest")]
[Table("TTCLIASS")]
public partial class TTCLIASS
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cliente
    /// </summary>
    [Key]
    public int tt_conto { get; set; }

    /// <summary>
    /// Codice destin.
    /// </summary>
    [Key]
    public int tt_coddest { get; set; }
}
