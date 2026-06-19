using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codtcos")]
public partial class tabtco
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo di costo
    /// </summary>
    [Key]
    public short tb_codtcos { get; set; }

    /// <summary>
    /// Descrizione tipo di costo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_destcos { get; set; } = null!;

    /// <summary>
    /// Percentuale sul totale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_perc { get; set; }
}
