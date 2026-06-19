using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Decodicfica codici anagrafica generale
/// </summary>
[Table("decoana")]
public partial class decoana
{
    /// <summary>
    /// Vecchio Codice Anagrafico
    /// </summary>
    [Key]
    public int da_codold { get; set; }

    /// <summary>
    /// Nuovo Codice Anagrafico
    /// </summary>
    public int da_codnew { get; set; }
}
