using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tt_oldcodoppo", "codditt", "instid")]
[Table("TTSYNOPPOR")]
public partial class TTSYNOPPOR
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
    /// Codice opportunità vecchio (del client)
    /// </summary>
    [Key]
    public int tt_oldcodoppo { get; set; }

    /// <summary>
    /// Codice opportunità nuovo (del server)
    /// </summary>
    public int tt_newcodoppo { get; set; }
}
