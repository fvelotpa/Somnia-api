using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// elenco relazioni nella lista
/// </summary>
[PrimaryKey("sul_relid", "sul_codsuli")]
[Table("suliste")]
[Index("sul_relid", Name = "suliste_sur_relid")]
public partial class suliste
{
    /// <summary>
    /// id relazione (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int sul_relid { get; set; }

    /// <summary>
    /// id lista relazioni
    /// </summary>
    [Key]
    public int sul_codsuli { get; set; }
}
