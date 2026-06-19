using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Decodicfica codici Ufficio Unico
/// </summary>
[Table("decoufu")]
public partial class decoufu
{
    /// <summary>
    /// Vecchio CodiceUfficio Unico
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string du_codold { get; set; } = null!;

    /// <summary>
    /// Nuovo Codice Ufficio Unico
    /// </summary>
    public short du_codnew { get; set; }
}
