using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella  tipo partecipazione
/// </summary>
[Table("tabcapl")]
public partial class tabcapl
{
    /// <summary>
    /// Codice tipo partecipazione
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codcapl { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_descapl { get; set; } = null!;
}
