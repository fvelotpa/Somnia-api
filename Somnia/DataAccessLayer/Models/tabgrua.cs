using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Gruppi di aziende
/// </summary>
[Table("tabgrua")]
public partial class tabgrua
{
    /// <summary>
    /// Codice gruppo aziende
    /// </summary>
    [Key]
    public short tb_codgrua { get; set; }

    /// <summary>
    /// Descrizione gruppo aziende
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desgrua { get; set; }

    /// <summary>
    /// cod. p.dei conti di CA 2
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcca { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro dientita (per l&apos;applic. degli schemi)
    /// </summary>
    public short tb_codtcdc { get; set; }
}
