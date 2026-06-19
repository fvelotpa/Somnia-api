using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Qualifica richiesta per svolgere l&apos;attività
/// </summary>
[PrimaryKey("codditt", "qt_codtaco", "qt_codqpro")]
[Table("qprotaco")]
public partial class qprotaco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo attività/contatto (max 99)
    /// </summary>
    [Key]
    public short qt_codtaco { get; set; }

    /// <summary>
    /// Codice  qualifica professionale
    /// </summary>
    [Key]
    public short qt_codqpro { get; set; }
}
