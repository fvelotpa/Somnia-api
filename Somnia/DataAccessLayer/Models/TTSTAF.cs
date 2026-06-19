using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_riga", "codditt")]
[Table("TTSTAF")]
public partial class TTSTAF
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// numero progressivo di riga
    /// </summary>
    [Key]
    public int tt_riga { get; set; }

    /// <summary>
    /// descrizione da stampare (contenuto riga di stampa)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tt_desstampa { get; set; }
}
