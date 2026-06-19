using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Modalità di incasso (intrastat servizi)
/// </summary>
[Table("tabmodi")]
[Index("tb_codmodi", Name = "tabmodi_tb_coderog", IsUnique = true)]
public partial class tabmodi
{
    /// <summary>
    /// Cod. modalità incasso (intrastat servizi)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codmodi { get; set; } = null!;

    /// <summary>
    /// Descr. modalità incasso
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmodi { get; set; }
}
