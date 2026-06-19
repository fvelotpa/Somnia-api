using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella patrimonio destinato a specifico affare
/// </summary>
[Table("tabctaf")]
public partial class tabctaf
{
    /// <summary>
    /// Codice patrimonio destinato a specifico affare
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codctaf { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string tb_desctaf { get; set; } = null!;
}
