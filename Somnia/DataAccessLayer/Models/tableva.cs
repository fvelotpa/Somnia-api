using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Legami evasione documenti
/// </summary>
[Table("tableva")]
public partial class tableva
{
    /// <summary>
    /// Codice legame
    /// </summary>
    [Key]
    public int tb_codleva { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string tb_desleva { get; set; } = null!;

    /// <summary>
    /// Tipo gestione - Offerte/Ordini/Doc. di magazzino
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_detipogest { get; set; } = null!;

    /// <summary>
    /// Tipo doc. di dest.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_detipork { get; set; } = null!;

    /// <summary>
    /// Tipo gestione - Offerte/Ordini/Doc. di magazzino
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_ortipogest { get; set; } = null!;

    /// <summary>
    /// Tipo doc. di origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ortipork { get; set; } = null!;
}
