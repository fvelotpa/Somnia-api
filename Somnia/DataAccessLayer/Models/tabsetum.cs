using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Settori /aree di CA per le commesse
/// </summary>
[PrimaryKey("tb_codseta", "codditt")]
public partial class tabsetum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice settore
    /// </summary>
    [Key]
    public int tb_codseta { get; set; }

    /// <summary>
    /// Descrizione settore
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desseta { get; set; }

    /// <summary>
    /// Codice area a cui il settore app.
    /// </summary>
    public short tb_areaseta { get; set; }
}
