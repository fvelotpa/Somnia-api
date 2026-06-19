using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Decodicfica codici Comuni
/// </summary>
[Table("decocom")]
public partial class decocom
{
    /// <summary>
    /// Vecchio Codice Comune
    /// </summary>
    [Key]
    public int dc_codold { get; set; }

    /// <summary>
    /// Nuovo Codice Comune
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string dc_codnew { get; set; } = null!;
}
