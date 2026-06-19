using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("stproc")]
public partial class stproc
{
    /// <summary>
    /// Nome stored proc.
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string sp_nome { get; set; } = null!;

    /// <summary>
    /// Testo della stored procedure
    /// </summary>
    [Unicode(false)]
    public string? sp_testo { get; set; }
}
