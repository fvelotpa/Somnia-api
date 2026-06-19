using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi consuntivi
/// </summary>
[Table("tabtcex")]
public partial class tabtcex
{
    /// <summary>
    /// Codice tipo consuntivo
    /// </summary>
    [Key]
    public short tb_codtcex { get; set; }

    /// <summary>
    /// Descrizione tipo consuntivo
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tb_destcex { get; set; }

    /// <summary>
    /// Nome file exel per consuntivo
    /// </summary>
    [StringLength(50)]
    public string? tb_xslname { get; set; }
}
