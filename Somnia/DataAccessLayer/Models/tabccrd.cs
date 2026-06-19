using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella causali di cessazione
/// </summary>
[Table("tabccrd")]
public partial class tabccrd
{
    /// <summary>
    /// Codice causale di cessazione
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codccrd { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desccrd { get; set; } = null!;
}
