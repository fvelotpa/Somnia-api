using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella attività IVA
/// </summary>
[Table("tabcamf")]
public partial class tabcamf
{
    /// <summary>
    /// Codice attività iva
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codcamf { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_descamf { get; set; } = null!;
}
