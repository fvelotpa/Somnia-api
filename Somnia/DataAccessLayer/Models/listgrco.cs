using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "lsg_codgrco", "lsg_codtcos")]
[Table("listgrco")]
public partial class listgrco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Raggruppamento Tipo di costo
    /// </summary>
    [Key]
    public short lsg_codgrco { get; set; }

    /// <summary>
    /// Tipo di costo
    /// </summary>
    [Key]
    public short lsg_codtcos { get; set; }

    /// <summary>
    /// Percentuale sul totale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lsg_perc { get; set; }
}
