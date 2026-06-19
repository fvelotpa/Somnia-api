using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi post (SU)
/// </summary>
[Table("tabsutp")]
public partial class tabsutp
{
    /// <summary>
    /// cod. tipo post (non significativo)
    /// </summary>
    [Key]
    public short tb_codsutp { get; set; }

    /// <summary>
    /// Descr. tipo post(quello che l&apos;utente vede)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_dessutp { get; set; }
}
