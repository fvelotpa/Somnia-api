using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Esclusione conti da zoom anagrafiche
/// </summary>
[PrimaryKey("es_codpco", "es_coddit", "es_conto")]
[Table("esconti")]
public partial class esconti
{
    /// <summary>
    /// cod. piano dei conti
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string es_codpco { get; set; } = null!;

    /// <summary>
    /// cod. ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string es_coddit { get; set; } = null!;

    /// <summary>
    /// conto da escludere
    /// </summary>
    [Key]
    public int es_conto { get; set; }
}
