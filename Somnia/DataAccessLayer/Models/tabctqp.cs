using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella tipi proprietà
/// </summary>
[Table("tabctqp")]
public partial class tabctqp
{
    /// <summary>
    /// Codice tipo proprietà
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codctqp { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desctqp { get; set; } = null!;
}
