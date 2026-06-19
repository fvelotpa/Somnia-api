using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Moduli collegati agli oggetti del database
/// </summary>
[PrimaryKey("eom_eogid", "eom_modulo")]
[Table("eroggettim")]
public partial class eroggettim
{
    /// <summary>
    /// Progressivo Oggetto (da eroggetti)
    /// </summary>
    [Key]
    public int eom_eogid { get; set; }

    /// <summary>
    /// Codice modulo di business
    /// </summary>
    [Key]
    public short eom_modulo { get; set; }
}
