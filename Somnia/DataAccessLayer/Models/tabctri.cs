using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tribunali e CCIAA
/// </summary>
[Table("tabctri")]
public partial class tabctri
{
    /// <summary>
    /// Codice tribunale e CCIAA
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codctri { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desctri { get; set; } = null!;
}
