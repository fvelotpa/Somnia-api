using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella cariche
/// </summary>
[Table("tabccam")]
public partial class tabccam
{
    /// <summary>
    /// Codice carica
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codccam { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desccam { get; set; } = null!;
}
