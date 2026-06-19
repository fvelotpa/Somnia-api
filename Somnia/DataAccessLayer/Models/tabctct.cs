using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella  tipo controllo gruppo
/// </summary>
[Table("tabctct")]
public partial class tabctct
{
    /// <summary>
    /// Codice tipo controllo gruppo
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codctct { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desctct { get; set; } = null!;
}
