using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella enti licenza
/// </summary>
[Table("tabclic")]
public partial class tabclic
{
    /// <summary>
    /// Codice ente licenza
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codclic { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desclic { get; set; } = null!;
}
