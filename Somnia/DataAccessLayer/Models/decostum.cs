using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Decodicfica codici Stati
/// </summary>
public partial class decostum
{
    /// <summary>
    /// Vecchio Codice Stato
    /// </summary>
    [Key]
    public int ds_codold { get; set; }

    /// <summary>
    /// Nuovo Codice Stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ds_codnew { get; set; } = null!;
}
