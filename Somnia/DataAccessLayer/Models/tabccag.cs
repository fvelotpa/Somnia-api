using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella limitazioni capacità di agire
/// </summary>
[Table("tabccag")]
public partial class tabccag
{
    /// <summary>
    /// Codice limitazioni capacità di agire
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codccag { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desccag { get; set; } = null!;
}
