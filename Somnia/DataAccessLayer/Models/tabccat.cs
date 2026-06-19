using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella cariche tecniche
/// </summary>
[Table("tabccat")]
public partial class tabccat
{
    /// <summary>
    /// Codice carica tecnica
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codccat { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desccat { get; set; } = null!;
}
