using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tipo strumenti finanziari
/// </summary>
[Table("tabctsf")]
public partial class tabctsf
{
    /// <summary>
    /// Codice tipo strumenti finanziari
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codctsf { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desctsf { get; set; } = null!;
}
