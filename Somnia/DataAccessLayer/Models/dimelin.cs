using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco campi dimensioni (tabdime) in lingua
/// </summary>
[PrimaryKey("tb_coddimd", "tb_codling")]
[Table("dimelin")]
public partial class dimelin
{
    /// <summary>
    /// n. progr. di campo, cioè della dim -PK di TABDIME
    /// </summary>
    [Key]
    public int tb_coddimd { get; set; }

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public short tb_codling { get; set; }

    /// <summary>
    /// Descrizione del campo (della dimensione)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desdimd { get; set; }
}
