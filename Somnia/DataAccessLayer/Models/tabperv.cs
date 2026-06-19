using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Modalità acq. contatto/lead
/// </summary>
[PrimaryKey("tb_codperv", "codditt")]
[Table("tabperv")]
public partial class tabperv
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice modalità acq. contatto/lead
    /// </summary>
    [Key]
    public short tb_codperv { get; set; }

    /// <summary>
    /// Descrizione  modalità acq. contatto/lead
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desperv { get; set; }
}
