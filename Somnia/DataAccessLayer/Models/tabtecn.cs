using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Esenzione CONAI
/// </summary>
[PrimaryKey("codditt", "tb_codtecn")]
[Table("tabtecn")]
public partial class tabtecn
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice esenzione CONAI
    /// </summary>
    [Key]
    public short tb_codtecn { get; set; }

    /// <summary>
    /// Descrizione esenzione CONAI
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_destecn { get; set; }
}
