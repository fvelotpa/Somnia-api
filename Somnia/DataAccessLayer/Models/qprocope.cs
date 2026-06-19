using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Altre qualifiche professionali degli operatori
/// </summary>
[PrimaryKey("codditt", "qc_codcope", "qc_codqpro")]
[Table("qprocope")]
public partial class qprocope
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Operaio
    /// </summary>
    [Key]
    public short qc_codcope { get; set; }

    /// <summary>
    /// Cod. qualif. professionale
    /// </summary>
    [Key]
    public short qc_codqpro { get; set; }
}
