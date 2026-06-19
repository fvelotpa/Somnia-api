using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella imprese di pulizia
/// </summary>
[Table("tabccip")]
public partial class tabccip
{
    /// <summary>
    /// Codice impresa di pulizie
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codccip { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desccip { get; set; } = null!;
}
