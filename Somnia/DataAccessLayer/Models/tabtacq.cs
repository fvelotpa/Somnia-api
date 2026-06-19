using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi operazioni Iva
/// </summary>
[Table("tabtacq")]
public partial class tabtacq
{
    /// <summary>
    /// Cod. Tipo operazione iva
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codtacq { get; set; } = null!;

    /// <summary>
    /// descr. tipo operazione iva
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_destacq { get; set; }
}
