using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Parametri per eleborazioni schedulate estrazione dati datawarehose (DWH) (tabscen) in lingua
/// </summary>
[PrimaryKey("tb_codscen", "tb_codling")]
[Table("scenlin")]
public partial class scenlin
{
    /// <summary>
    /// id scenario (1=vendite/acq/ordini/impegni, 2= ... ecc.) - PK tabscen
    /// </summary>
    [Key]
    public short tb_codscen { get; set; }

    /// <summary>
    /// Cod. lingua
    /// </summary>
    [Key]
    public short tb_codling { get; set; }

    /// <summary>
    /// descr. scenario (per i range dal 501 in poi, scenari personalizzati)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desscen { get; set; }
}
