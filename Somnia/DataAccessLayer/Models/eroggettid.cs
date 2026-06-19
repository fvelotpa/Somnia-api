using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Campi collegati agli oggetti del database
/// </summary>
[PrimaryKey("eod_eogid", "eod_campo")]
[Table("eroggettid")]
public partial class eroggettid
{
    /// <summary>
    /// Progressivo Oggetto (di emoggetti)
    /// </summary>
    [Key]
    public int eod_eogid { get; set; }

    /// <summary>
    /// Nome campo di business
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string eod_campo { get; set; } = null!;
}
