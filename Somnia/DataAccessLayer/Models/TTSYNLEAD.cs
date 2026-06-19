using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tt_oldcodlead", "codditt", "instid")]
[Table("TTSYNLEADS")]
public partial class TTSYNLEAD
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
    /// Codice lead vecchio (del client)
    /// </summary>
    [Key]
    public int tt_oldcodlead { get; set; }

    /// <summary>
    /// Codice lead nuovo (del server)
    /// </summary>
    public int tt_newcodlead { get; set; }
}
