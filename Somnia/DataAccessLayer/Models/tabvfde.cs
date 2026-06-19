using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Voci Finanziarie dettagli
/// </summary>
[Table("tabvfde")]
public partial class tabvfde
{
    /// <summary>
    /// Cod. voce finanziaria
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codvfde { get; set; } = null!;

    /// <summary>
    /// Descrizione Voce finanzaiaria (dettaglio)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desvfde { get; set; }

    /// <summary>
    /// Cod. gruppo voci finanziarie (padre)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string tb_codvfgrp { get; set; } = null!;
}
