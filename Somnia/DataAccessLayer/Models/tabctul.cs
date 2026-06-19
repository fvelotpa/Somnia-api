using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tipo unità locali
/// </summary>
[Table("tabctul")]
public partial class tabctul
{
    /// <summary>
    /// Codice tipo unità locali
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codctul { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desctul { get; set; } = null!;
}
