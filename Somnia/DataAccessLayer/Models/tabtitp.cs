using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Titolo di possesso
/// </summary>
[PrimaryKey("tb_codtitp", "tb_anno")]
[Table("tabtitp")]
public partial class tabtitp
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codtitp { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destitp { get; set; }
}
