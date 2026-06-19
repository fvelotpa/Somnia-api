using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Studi (in studi associati e ass.categoria)
/// </summary>
[Table("tabstud")]
public partial class tabstud
{
    /// <summary>
    /// Codice studio
    /// </summary>
    [Key]
    public short tb_codstud { get; set; }

    /// <summary>
    /// Descrizione studio (o sede locale ass. categoria)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desstud { get; set; }
}
