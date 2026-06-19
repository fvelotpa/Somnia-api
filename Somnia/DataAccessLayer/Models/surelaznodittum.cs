using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Filtri sulle relazioni per ditta
/// </summary>
[PrimaryKey("codditt", "sur_relid")]
[Index("codditt", Name = "surelaznoditta_codditt")]
[Index("sur_relid", Name = "surelaznoditta_sur_relid")]
public partial class surelaznodittum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id relazione (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int sur_relid { get; set; }
}
