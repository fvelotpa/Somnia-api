using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Centri di lavoro per operatore
/// </summary>
[PrimaryKey("codditt", "cc_codcope", "cc_codcent")]
[Table("centcope")]
public partial class centcope
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Operatore
    /// </summary>
    [Key]
    public short cc_codcope { get; set; }

    /// <summary>
    /// Codice Centro di lavoro
    /// </summary>
    [Key]
    public short cc_codcent { get; set; }
}
